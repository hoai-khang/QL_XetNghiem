using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using QL_XetNghiem.Models;

namespace QL_XetNghiem.DAL
{
    internal static class TaiKhoanDAL
    {
        internal static UserSession DangNhap(string tenDangNhap, string matKhau, out bool biKhoa)
        {
            biKhoa = false;
            if (tenDangNhap.Length > 50 || matKhau.Length > 128)
                return null;

            const string sql = @"SELECT tk.MaTK, tk.TenDangNhap, nv.MaNV, nv.HoTen, tk.VaiTro,
                                        tk.TrangThai, nv.TrangThai
                                 FROM dbo.TaiKhoan tk JOIN dbo.NhanVien nv ON nv.MaNV = tk.MaNV
                                 WHERE tk.TenDangNhap = @TenDangNhap
                                   AND CONVERT(varbinary(256), tk.MatKhau) = CONVERT(varbinary(256), @MatKhau)
                                   AND DATALENGTH(tk.MatKhau) = DATALENGTH(@MatKhau)";
            using (var connection = Database.OpenConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@TenDangNhap", SqlDbType.NVarChar, 50).Value = tenDangNhap;
                command.Parameters.Add("@MatKhau", SqlDbType.NVarChar, 128).Value = matKhau;
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;

                    biKhoa = !reader.GetBoolean(5) || !reader.GetBoolean(6);
                    if (biKhoa)
                        return null;

                    return new UserSession(reader.GetString(0), reader.GetString(1),
                        reader.GetString(2), reader.GetString(3), reader.GetString(4));
                }
            }
        }

        internal static readonly string[] ValidRoles = { "Admin", "TiepNhan", "XetNghiem" };

        private static SqlParameter Code(string name, string value)
        {
            return new SqlParameter(name, SqlDbType.VarChar, 12) { Value = value };
        }

        private static void EnsureAdmin()
        {
            var user = UserSession.Current;
            if (user == null || user.VaiTro != "Admin")
                throw new InvalidOperationException("Chỉ tài khoản Admin mới có quyền quản lý tài khoản.");
        }

        private static void ValidatePassword(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 6 || password.Length > 128)
                throw new InvalidOperationException("Mật khẩu phải có độ dài từ 6 đến 128 ký tự.");
        }

        private static void ValidateRole(string role)
        {
            if (string.IsNullOrEmpty(role) || !ValidRoles.Contains(role))
                throw new InvalidOperationException("Vai trò không hợp lệ.");
        }

        private static DataTable Read(string sql, params SqlParameter[] parameters)
        {
            using (var cn = Database.OpenConnection())
            using (var cmd = new SqlCommand(sql, cn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        internal static DataTable Search(string keyword)
        {
            EnsureAdmin();
            string literal = (keyword ?? string.Empty).Trim()
                .Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
            return Read(@"SELECT tk.MaTK, tk.TenDangNhap, tk.MaNV, nv.HoTen AS TenNhanVien,
                    nv.ChucVu, nv.TrangThai AS NhanVienHoatDong, tk.VaiTro, tk.TrangThai,
                    CASE WHEN tk.TrangThai = 1 THEN N'Hoạt động' ELSE N'Đã khóa' END AS TenTrangThai
                FROM dbo.TaiKhoan tk
                JOIN dbo.NhanVien nv ON tk.MaNV = nv.MaNV
                WHERE tk.MaTK LIKE @k OR tk.TenDangNhap LIKE @k OR tk.MaNV LIKE @k
                    OR nv.HoTen LIKE @k OR tk.VaiTro LIKE @k
                ORDER BY tk.MaTK",
                new SqlParameter("@k", SqlDbType.NVarChar, -1) { Value = "%" + literal + "%" });
        }

        internal static DataTable EmployeesWithoutAccount()
        {
            EnsureAdmin();
            return Read(@"SELECT nv.MaNV, nv.MaNV + N' - ' + nv.HoTen + N' (' + nv.ChucVu + N')' AS HienThi
                FROM dbo.NhanVien nv
                WHERE nv.TrangThai = 1
                  AND NOT EXISTS (SELECT 1 FROM dbo.TaiKhoan tk WHERE tk.MaNV = nv.MaNV)
                ORDER BY nv.MaNV");
        }

        internal static string Create(TaiKhoan account, string password)
        {
            EnsureAdmin();
            if (account == null)
                throw new InvalidOperationException("Thông tin tài khoản không hợp lệ.");
            string username = (account.TenDangNhap ?? string.Empty).Trim();
            if (username.Length == 0 || username.Length > 50)
                throw new InvalidOperationException("Tên đăng nhập phải từ 1 đến 50 ký tự.");
            if (username.Any(char.IsWhiteSpace))
                throw new InvalidOperationException("Tên đăng nhập không được chứa khoảng trắng.");
            if (string.IsNullOrEmpty(account.MaNV))
                throw new InvalidOperationException("Vui lòng chọn nhân viên.");
            ValidateRole(account.VaiTro);
            ValidatePassword(password);

            using (var cn = Database.OpenConnection())
            using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
            using (var cmd = cn.CreateCommand())
            {
                cmd.Transaction = tx;

                // 1. Kiểm tra nhân viên tồn tại và đang hoạt động.
                cmd.CommandText = "SELECT COUNT(*) FROM dbo.NhanVien WITH (HOLDLOCK) WHERE MaNV = @nv AND TrangThai = 1";
                cmd.Parameters.Add(Code("@nv", account.MaNV));
                if ((int)cmd.ExecuteScalar() != 1)
                    throw new InvalidOperationException("Nhân viên không tồn tại hoặc đã ngừng hoạt động.");

                // 2. Chống trùng MaNV.
                cmd.Parameters.Clear();
                cmd.CommandText = "SELECT COUNT(*) FROM dbo.TaiKhoan WITH (TABLOCKX, HOLDLOCK) WHERE MaNV = @nv";
                cmd.Parameters.Add(Code("@nv", account.MaNV));
                if ((int)cmd.ExecuteScalar() > 0)
                    throw new InvalidOperationException("Nhân viên này đã có tài khoản trong hệ thống.");

                // 3. Chống trùng TenDangNhap.
                cmd.Parameters.Clear();
                cmd.CommandText = "SELECT COUNT(*) FROM dbo.TaiKhoan WHERE TenDangNhap = @u";
                cmd.Parameters.Add("@u", SqlDbType.NVarChar, 50).Value = username;
                if ((int)cmd.ExecuteScalar() > 0)
                    throw new InvalidOperationException("Tên đăng nhập đã tồn tại.");

                // 4. Sinh mã tự động dạng TK01, TK02, ...
                cmd.Parameters.Clear();
                cmd.CommandText = @"SELECT ISNULL(MAX(TRY_CONVERT(bigint, SUBSTRING(MaTK, 3, 10))), 0) + 1
                    FROM dbo.TaiKhoan WITH (TABLOCKX, HOLDLOCK)
                    WHERE MaTK LIKE 'TK[0-9]%' AND SUBSTRING(MaTK, 3, 10) NOT LIKE '%[^0-9]%'";
                string maTK = "TK" + ((long)cmd.ExecuteScalar()).ToString("D2", CultureInfo.InvariantCulture);
                if (maTK.Length > 12)
                    throw new InvalidOperationException("Đã hết mã tài khoản.");

                // 5. Thêm tài khoản.
                cmd.CommandText = @"INSERT dbo.TaiKhoan (MaTK, TenDangNhap, MatKhau, MaNV, VaiTro, TrangThai)
                    VALUES (@tk, @u, @p, @nv, @r, @tt)";
                cmd.Parameters.Add(Code("@tk", maTK));
                cmd.Parameters.Add("@u", SqlDbType.NVarChar, 50).Value = username;
                cmd.Parameters.Add("@p", SqlDbType.NVarChar, 128).Value = password;
                cmd.Parameters.Add(Code("@nv", account.MaNV));
                cmd.Parameters.Add("@r", SqlDbType.VarChar, 12).Value = account.VaiTro;
                cmd.Parameters.Add("@tt", SqlDbType.Bit).Value = account.TrangThai;
                cmd.ExecuteNonQuery();

                tx.Commit();
                return maTK;
            }
        }

        internal static void Update(TaiKhoan account, TaiKhoan before)
        {
            EnsureAdmin();
            if (account == null || before == null || string.IsNullOrEmpty(account.MaTK))
                throw new InvalidOperationException("Vui lòng chọn tài khoản cần sửa.");
            ValidateRole(account.VaiTro);

            if (account.MaTK == UserSession.Current.MaTK)
            {
                if (!account.TrangThai)
                    throw new InvalidOperationException("Không thể tự khóa tài khoản đang đăng nhập.");
                if (account.VaiTro != "Admin")
                    throw new InvalidOperationException("Không thể tự hạ vai trò khỏi Admin.");
            }

            using (var cn = Database.OpenConnection())
            using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
            using (var cmd = cn.CreateCommand())
            {
                cmd.Transaction = tx;

                // Khóa toàn bộ bảng TaiKhoan trong lúc kiểm tra để tránh mất Admin cuối cùng đồng thời.
                cmd.CommandText = @"SELECT tk.VaiTro, tk.TrangThai
                    FROM dbo.TaiKhoan tk WITH (TABLOCKX, HOLDLOCK)
                    WHERE tk.MaTK = @tk";
                cmd.Parameters.Add(Code("@tk", account.MaTK));
                string currentRole;
                bool currentActive;
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        throw new InvalidOperationException("Tài khoản không tồn tại hoặc đã bị xóa.");
                    currentRole = reader.GetString(0);
                    currentActive = reader.GetBoolean(1);
                }

                // Bảo vệ tài khoản Admin đang hoạt động cuối cùng (xét cả trạng thái TaiKhoan và NhanVien).
                if (currentRole == "Admin" && currentActive && (account.VaiTro != "Admin" || !account.TrangThai))
                {
                    cmd.Parameters.Clear();
                    cmd.CommandText = @"SELECT COUNT(*)
                        FROM dbo.TaiKhoan tk WITH (HOLDLOCK)
                        JOIN dbo.NhanVien nv WITH (HOLDLOCK) ON tk.MaNV = nv.MaNV
                        WHERE tk.VaiTro = 'Admin' AND tk.TrangThai = 1 AND nv.TrangThai = 1
                          AND tk.MaTK <> @tk";
                    cmd.Parameters.Add(Code("@tk", account.MaTK));
                    if ((int)cmd.ExecuteScalar() == 0)
                        throw new InvalidOperationException("Không thể khóa hoặc hạ quyền tài khoản Admin đang hoạt động cuối cùng.");
                }

                cmd.Parameters.Clear();
                cmd.CommandText = @"UPDATE dbo.TaiKhoan
                    SET VaiTro = @r, TrangThai = @tt
                    WHERE MaTK = @tk AND VaiTro = @oldR AND TrangThai = @oldTt";
                cmd.Parameters.Add(Code("@tk", account.MaTK));
                cmd.Parameters.Add("@r", SqlDbType.VarChar, 12).Value = account.VaiTro;
                cmd.Parameters.Add("@tt", SqlDbType.Bit).Value = account.TrangThai;
                cmd.Parameters.Add("@oldR", SqlDbType.VarChar, 12).Value = before.VaiTro;
                cmd.Parameters.Add("@oldTt", SqlDbType.Bit).Value = before.TrangThai;

                if (cmd.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("Dữ liệu tài khoản đã thay đổi. Vui lòng hủy thao tác và tải lại.");

                tx.Commit();
            }
        }

        internal static void ResetPassword(string maTK, string newPassword)
        {
            EnsureAdmin();
            if (string.IsNullOrEmpty(maTK))
                throw new InvalidOperationException("Vui lòng chọn tài khoản cần đặt lại mật khẩu.");
            ValidatePassword(newPassword);

            using (var cn = Database.OpenConnection())
            using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
            using (var cmd = cn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = "UPDATE dbo.TaiKhoan SET MatKhau = @p WHERE MaTK = @tk";
                cmd.Parameters.Add(Code("@tk", maTK));
                cmd.Parameters.Add("@p", SqlDbType.NVarChar, 128).Value = newPassword;
                if (cmd.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("Tài khoản không tồn tại hoặc đã bị xóa.");
                tx.Commit();
            }
        }
    }
}
