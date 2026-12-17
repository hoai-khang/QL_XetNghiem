using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using QL_XetNghiem.Models;

namespace QL_XetNghiem.DAL
{
    internal static class MauXetNghiemDAL
    {
        internal const string DaLay = "Đã lấy";
        internal const string DangXuLy = "Đang xử lý";
        internal const string DaXuLy = "Đã xử lý";
        internal const string KhongDat = "Không đạt";

        internal static readonly string[] ValidStatuses = { DaLay, DangXuLy, DaXuLy, KhongDat };

        private const string ChoLayMau = "Chờ lấy mẫu";
        private const string DaLayMau = "Đã lấy mẫu";
        private const string DangXetNghiem = "Đang xét nghiệm";

        private static SqlParameter Code(string name, string value)
        {
            return new SqlParameter(name, SqlDbType.VarChar, 12) { Value = value };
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

        private static void EnsureAuthorized()
        {
            var user = UserSession.Current;
            if (user == null || (user.VaiTro != "Admin" && user.VaiTro != "XetNghiem"))
                throw new InvalidOperationException("Bạn không có quyền thực hiện thao tác trên mẫu xét nghiệm.");
        }

        private static string NormalizeNote(string note)
        {
            return string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        }

        private static void ValidateStatus(string status)
        {
            if (string.IsNullOrEmpty(status) || !ValidStatuses.Contains(status))
                throw new InvalidOperationException("Trạng thái mẫu xét nghiệm không hợp lệ.");
        }

        internal static DataTable Search(string keyword)
        {
            string literal = (keyword ?? string.Empty).Trim()
                .Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
            return Read(@"SELECT m.MaMau, m.MaPhieu, p.MaBN, b.HoTen AS TenBenhNhan,
                    m.LoaiMau, m.ThoiGianLayMau, m.MaNVLayMau, n.HoTen AS NhanVienLayMau,
                    m.TrangThai, m.GhiChu,
                    CAST(CASE WHEN EXISTS (
                        SELECT 1 FROM dbo.KetQuaXetNghiem k
                        WHERE k.MaPhieu = m.MaPhieu AND k.MaMau = m.MaMau
                    ) THEN 1 ELSE 0 END AS bit) AS CoKetQua
                FROM dbo.MauXetNghiem m
                JOIN dbo.PhieuXetNghiem p ON m.MaPhieu = p.MaPhieu
                JOIN dbo.BenhNhan b ON p.MaBN = b.MaBN
                JOIN dbo.NhanVien n ON m.MaNVLayMau = n.MaNV
                WHERE m.MaMau LIKE @k OR m.MaPhieu LIKE @k OR p.MaBN LIKE @k
                    OR b.HoTen LIKE @k OR m.LoaiMau LIKE @k OR m.TrangThai LIKE @k
                ORDER BY m.ThoiGianLayMau DESC, m.MaMau DESC",
                new SqlParameter("@k", SqlDbType.NVarChar, -1) { Value = "%" + literal + "%" });
        }

        internal static DataTable EligibleSlips()
        {
            return Read(@"SELECT p.MaPhieu, p.NgayLap, p.MaBN, b.HoTen, p.TrangThai,
                    p.MaPhieu + N' - ' + b.HoTen + N' (' + p.TrangThai + N')' AS HienThi
                FROM dbo.PhieuXetNghiem p
                JOIN dbo.BenhNhan b ON p.MaBN = b.MaBN
                WHERE p.TrangThai IN (N'Chờ lấy mẫu', N'Đã lấy mẫu', N'Đang xét nghiệm')
                ORDER BY p.NgayLap DESC, p.MaPhieu DESC");
        }

        internal static DataTable SampleTypesForSlip(string maPhieu)
        {
            if (string.IsNullOrEmpty(maPhieu))
                return new DataTable();
            return Read(@"SELECT DISTINCT x.LoaiMau
                FROM dbo.ChiTietPhieuXetNghiem d
                JOIN dbo.LoaiXetNghiem x ON d.MaXN = x.MaXN
                WHERE d.MaPhieu = @p
                ORDER BY x.LoaiMau", Code("@p", maPhieu));
        }

        internal static DataTable TestsForSlip(string maPhieu)
        {
            if (string.IsNullOrEmpty(maPhieu))
                return new DataTable();
            return Read(@"SELECT d.MaXN, x.TenXN, x.NhomXN, x.LoaiMau
                FROM dbo.ChiTietPhieuXetNghiem d
                JOIN dbo.LoaiXetNghiem x ON d.MaXN = x.MaXN
                WHERE d.MaPhieu = @p
                ORDER BY d.MaXN", Code("@p", maPhieu));
        }

        internal static DataTable ActiveEmployees()
        {
            return Read(@"SELECT MaNV, MaNV + N' - ' + HoTen AS HienThi
                FROM dbo.NhanVien
                WHERE TrangThai = 1
                ORDER BY MaNV");
        }

        internal static string Create(MauXetNghiem sample)
        {
            EnsureAuthorized();
            if (sample == null || string.IsNullOrEmpty(sample.MaPhieu))
                throw new InvalidOperationException("Vui lòng chọn phiếu xét nghiệm.");
            if (string.IsNullOrWhiteSpace(sample.LoaiMau))
                throw new InvalidOperationException("Vui lòng chọn loại mẫu.");
            if (string.IsNullOrEmpty(sample.MaNVLayMau))
                throw new InvalidOperationException("Vui lòng chọn nhân viên lấy mẫu.");
            string status = string.IsNullOrEmpty(sample.TrangThai) ? DaLay : sample.TrangThai;
            ValidateStatus(status);
            string loaiMau = sample.LoaiMau.Trim();
            string normalizedNote = NormalizeNote(sample.GhiChu);

            using (var cn = Database.OpenConnection())
            using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
            using (var cmd = cn.CreateCommand())
            {
                cmd.Transaction = tx;

                // 1. Kiểm tra phiếu xét nghiệm tồn tại và đủ điều kiện lấy mẫu.
                cmd.CommandText = @"SELECT TrangThai, NgayLap
                    FROM dbo.PhieuXetNghiem WITH (UPDLOCK, HOLDLOCK)
                    WHERE MaPhieu = @p";
                cmd.Parameters.Add(Code("@p", sample.MaPhieu));
                string slipStatus;
                DateTime slipDate;
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        throw new InvalidOperationException("Phiếu xét nghiệm không tồn tại.");
                    slipStatus = reader.GetString(0);
                    slipDate = reader.GetDateTime(1);
                }

                if (slipStatus != ChoLayMau && slipStatus != DaLayMau && slipStatus != DangXetNghiem)
                    throw new InvalidOperationException("Không thể tạo mẫu cho phiếu đã hoàn thành hoặc đã trả kết quả.");

                if (sample.ThoiGianLayMau < slipDate)
                    throw new InvalidOperationException("Thời gian lấy mẫu không được trước ngày lập phiếu (" + slipDate.ToString("dd/MM/yyyy HH:mm") + ").");
                if (sample.ThoiGianLayMau > DateTime.Now.AddMinutes(5))
                    throw new InvalidOperationException("Thời gian lấy mẫu không được lớn hơn thời điểm hiện tại.");

                // 2. Kiểm tra loại mẫu thuộc chi tiết xét nghiệm của phiếu.
                cmd.Parameters.Clear();
                cmd.CommandText = @"SELECT COUNT(*)
                    FROM dbo.ChiTietPhieuXetNghiem d
                    JOIN dbo.LoaiXetNghiem x ON d.MaXN = x.MaXN
                    WHERE d.MaPhieu = @p AND x.LoaiMau = @lm";
                cmd.Parameters.Add(Code("@p", sample.MaPhieu));
                cmd.Parameters.Add("@lm", SqlDbType.NVarChar, 60).Value = loaiMau;
                if ((int)cmd.ExecuteScalar() == 0)
                    throw new InvalidOperationException("Loại mẫu không khớp với xét nghiệm nào trong phiếu.");

                // 3. Kiểm tra nhân viên lấy mẫu đang hoạt động.
                cmd.Parameters.Clear();
                cmd.CommandText = "SELECT COUNT(*) FROM dbo.NhanVien WHERE MaNV = @nv AND TrangThai = 1";
                cmd.Parameters.Add(Code("@nv", sample.MaNVLayMau));
                if ((int)cmd.ExecuteScalar() != 1)
                    throw new InvalidOperationException("Nhân viên lấy mẫu không tồn tại hoặc đã ngừng hoạt động.");

                // 4. Chống tạo trùng mẫu cùng (MaPhieu, LoaiMau) khi đã có mẫu khác 'Không đạt'.
                cmd.Parameters.Clear();
                cmd.CommandText = @"SELECT COUNT(*)
                    FROM dbo.MauXetNghiem WITH (UPDLOCK, HOLDLOCK)
                    WHERE MaPhieu = @p AND LoaiMau = @lm AND TrangThai <> N'Không đạt'";
                cmd.Parameters.Add(Code("@p", sample.MaPhieu));
                cmd.Parameters.Add("@lm", SqlDbType.NVarChar, 60).Value = loaiMau;
                if ((int)cmd.ExecuteScalar() > 0)
                    throw new InvalidOperationException("Phiếu này đã có mẫu " + loaiMau + " đang hiệu lực. Chỉ được lấy lại mẫu khi mẫu cũ ở trạng thái Không đạt.");

                // 5. Sinh mã mẫu tự động dạng M01, M02, ...
                cmd.Parameters.Clear();
                cmd.CommandText = @"SELECT ISNULL(MAX(TRY_CONVERT(bigint, SUBSTRING(MaMau, 2, 11))), 0) + 1
                    FROM dbo.MauXetNghiem WITH (TABLOCKX, HOLDLOCK)
                    WHERE MaMau LIKE 'M[0-9]%' AND SUBSTRING(MaMau, 2, 11) NOT LIKE '%[^0-9]%'";
                string maMau = "M" + ((long)cmd.ExecuteScalar()).ToString("D2", CultureInfo.InvariantCulture);
                if (maMau.Length > 12)
                    throw new InvalidOperationException("Đã hết mã mẫu xét nghiệm.");

                // 6. Thêm mẫu xét nghiệm.
                cmd.CommandText = @"INSERT dbo.MauXetNghiem
                    (MaMau, MaPhieu, LoaiMau, ThoiGianLayMau, MaNVLayMau, TrangThai, GhiChu)
                    VALUES (@m, @p, @lm, @tg, @nv, @tt, @gc)";
                cmd.Parameters.Add(Code("@m", maMau));
                cmd.Parameters.Add(Code("@p", sample.MaPhieu));
                cmd.Parameters.Add("@lm", SqlDbType.NVarChar, 60).Value = loaiMau;
                cmd.Parameters.Add("@tg", SqlDbType.DateTime).Value = sample.ThoiGianLayMau;
                cmd.Parameters.Add(Code("@nv", sample.MaNVLayMau));
                cmd.Parameters.Add("@tt", SqlDbType.NVarChar, 30).Value = status;
                cmd.Parameters.Add("@gc", SqlDbType.NVarChar, 250).Value = (object)normalizedNote ?? DBNull.Value;
                cmd.ExecuteNonQuery();

                // 7. Đồng bộ PhieuXetNghiem: Chờ lấy mẫu -> Đã lấy mẫu (không ghi đè trạng thái khác).
                if (slipStatus == ChoLayMau)
                {
                    cmd.Parameters.Clear();
                    cmd.CommandText = @"UPDATE dbo.PhieuXetNghiem
                        SET TrangThai = N'Đã lấy mẫu'
                        WHERE MaPhieu = @p AND TrangThai = N'Chờ lấy mẫu'";
                    cmd.Parameters.Add(Code("@p", sample.MaPhieu));
                    cmd.ExecuteNonQuery();
                }

                tx.Commit();
                return maMau;
            }
        }

        internal static void Update(MauXetNghiem sample, MauXetNghiem before)
        {
            EnsureAuthorized();
            if (sample == null || before == null || string.IsNullOrEmpty(sample.MaMau))
                throw new InvalidOperationException("Vui lòng chọn mẫu xét nghiệm cần cập nhật.");
            ValidateStatus(sample.TrangThai);
            if (string.IsNullOrEmpty(sample.MaNVLayMau))
                throw new InvalidOperationException("Vui lòng chọn nhân viên lấy mẫu.");
            string normalizedNote = NormalizeNote(sample.GhiChu);

            using (var cn = Database.OpenConnection())
            using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
            using (var cmd = cn.CreateCommand())
            {
                cmd.Transaction = tx;

                // 1. Lấy thông tin phiếu & kiểm tra mẫu còn tồn tại.
                cmd.CommandText = @"SELECT m.MaPhieu, m.LoaiMau, p.NgayLap
                    FROM dbo.MauXetNghiem m WITH (UPDLOCK, HOLDLOCK)
                    JOIN dbo.PhieuXetNghiem p ON m.MaPhieu = p.MaPhieu
                    WHERE m.MaMau = @m";
                cmd.Parameters.Add(Code("@m", sample.MaMau));
                string maPhieu, loaiMau;
                DateTime slipDate;
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        throw new InvalidOperationException("Mẫu xét nghiệm không tồn tại hoặc đã bị xóa.");
                    maPhieu = reader.GetString(0);
                    loaiMau = reader.GetString(1);
                    slipDate = reader.GetDateTime(2);
                }

                // 2. Kiểm tra mẫu đã có kết quả xét nghiệm hay chưa.
                cmd.Parameters.Clear();
                cmd.CommandText = @"SELECT COUNT(*)
                    FROM dbo.KetQuaXetNghiem WITH (UPDLOCK, HOLDLOCK)
                    WHERE MaPhieu = @p AND MaMau = @m";
                cmd.Parameters.Add(Code("@p", maPhieu));
                cmd.Parameters.Add(Code("@m", sample.MaMau));
                bool hasResults = (int)cmd.ExecuteScalar() > 0;

                if (hasResults)
                {
                    if (sample.TrangThai == KhongDat)
                        throw new InvalidOperationException("Không thể chuyển mẫu sang Không đạt vì đã có kết quả xét nghiệm.");
                    if (sample.MaNVLayMau != before.MaNVLayMau || sample.ThoiGianLayMau != before.ThoiGianLayMau)
                        throw new InvalidOperationException("Mẫu đã có kết quả xét nghiệm, không thể thay đổi nhân viên hoặc thời gian lấy mẫu.");
                }
                else
                {
                    if (sample.ThoiGianLayMau < slipDate)
                        throw new InvalidOperationException("Thời gian lấy mẫu không được trước ngày lập phiếu (" + slipDate.ToString("dd/MM/yyyy HH:mm") + ").");
                    if (sample.ThoiGianLayMau > DateTime.Now.AddMinutes(5))
                        throw new InvalidOperationException("Thời gian lấy mẫu không được lớn hơn thời điểm hiện tại.");

                    if (sample.MaNVLayMau != before.MaNVLayMau)
                    {
                        cmd.Parameters.Clear();
                        cmd.CommandText = "SELECT COUNT(*) FROM dbo.NhanVien WHERE MaNV = @nv AND TrangThai = 1";
                        cmd.Parameters.Add(Code("@nv", sample.MaNVLayMau));
                        if ((int)cmd.ExecuteScalar() != 1)
                            throw new InvalidOperationException("Nhân viên lấy mẫu không tồn tại hoặc đã ngừng hoạt động.");
                    }
                }

                // 3. Nếu phục hồi từ 'Không đạt' sang trạng thái hiệu lực, kiểm tra không trùng mẫu hiệu lực khác.
                if (before.TrangThai == KhongDat && sample.TrangThai != KhongDat)
                {
                    cmd.Parameters.Clear();
                    cmd.CommandText = @"SELECT COUNT(*)
                        FROM dbo.MauXetNghiem WITH (UPDLOCK, HOLDLOCK)
                        WHERE MaPhieu = @p AND LoaiMau = @lm AND MaMau <> @m AND TrangThai <> N'Không đạt'";
                    cmd.Parameters.Add(Code("@p", maPhieu));
                    cmd.Parameters.Add("@lm", SqlDbType.NVarChar, 60).Value = loaiMau;
                    cmd.Parameters.Add(Code("@m", sample.MaMau));
                    if ((int)cmd.ExecuteScalar() > 0)
                        throw new InvalidOperationException("Không thể kích hoạt lại mẫu này vì phiếu đã có mẫu " + loaiMau + " khác đang hiệu lực.");
                }

                // 4. Cập nhật với kiểm tra đồng thời (optimistic concurrency).
                cmd.Parameters.Clear();
                cmd.CommandText = @"UPDATE dbo.MauXetNghiem
                    SET ThoiGianLayMau = @tg, MaNVLayMau = @nv, TrangThai = @tt, GhiChu = @gc
                    WHERE MaMau = @m
                      AND ThoiGianLayMau = @oldTg
                      AND MaNVLayMau = @oldNv
                      AND TrangThai = @oldTt
                      AND ISNULL(GhiChu, N'') = ISNULL(@oldGc, N'')";
                cmd.Parameters.Add(Code("@m", sample.MaMau));
                cmd.Parameters.Add("@tg", SqlDbType.DateTime).Value = sample.ThoiGianLayMau;
                cmd.Parameters.Add(Code("@nv", sample.MaNVLayMau));
                cmd.Parameters.Add("@tt", SqlDbType.NVarChar, 30).Value = sample.TrangThai;
                cmd.Parameters.Add("@gc", SqlDbType.NVarChar, 250).Value = (object)normalizedNote ?? DBNull.Value;
                cmd.Parameters.Add("@oldTg", SqlDbType.DateTime).Value = before.ThoiGianLayMau;
                cmd.Parameters.Add(Code("@oldNv", before.MaNVLayMau));
                cmd.Parameters.Add("@oldTt", SqlDbType.NVarChar, 30).Value = before.TrangThai;
                cmd.Parameters.Add("@oldGc", SqlDbType.NVarChar, 250).Value = (object)NormalizeNote(before.GhiChu) ?? DBNull.Value;

                if (cmd.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("Dữ liệu mẫu đã thay đổi. Vui lòng hủy thao tác và tải lại.");

                tx.Commit();
            }
        }

        internal static void Delete(string maMau)
        {
            EnsureAuthorized();
            if (string.IsNullOrEmpty(maMau))
                throw new InvalidOperationException("Vui lòng chọn mẫu xét nghiệm cần xóa.");

            using (var cn = Database.OpenConnection())
            using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
            using (var cmd = cn.CreateCommand())
            {
                cmd.Transaction = tx;

                // 1. Lấy MaPhieu của mẫu và khóa bản ghi.
                cmd.CommandText = @"SELECT MaPhieu FROM dbo.MauXetNghiem WITH (UPDLOCK, HOLDLOCK) WHERE MaMau = @m";
                cmd.Parameters.Add(Code("@m", maMau));
                var slipObj = cmd.ExecuteScalar();
                if (slipObj == null || slipObj == DBNull.Value)
                    throw new InvalidOperationException("Mẫu xét nghiệm không tồn tại hoặc đã bị xóa.");
                string maPhieu = (string)slipObj;

                // 2. Chặn xóa nếu đã có kết quả xét nghiệm tham chiếu tới mẫu.
                cmd.Parameters.Clear();
                cmd.CommandText = @"SELECT COUNT(*) FROM dbo.KetQuaXetNghiem WITH (UPDLOCK, HOLDLOCK)
                    WHERE MaPhieu = @p AND MaMau = @m";
                cmd.Parameters.Add(Code("@p", maPhieu));
                cmd.Parameters.Add(Code("@m", maMau));
                if ((int)cmd.ExecuteScalar() > 0)
                    throw new InvalidOperationException("Không thể xóa mẫu vì đã phát sinh kết quả xét nghiệm.");

                // 3. Xóa mẫu.
                cmd.Parameters.Clear();
                cmd.CommandText = "DELETE FROM dbo.MauXetNghiem WHERE MaMau = @m";
                cmd.Parameters.Add(Code("@m", maMau));
                if (cmd.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("Mẫu xét nghiệm đã bị xóa.");

                // 4. Đồng bộ ngược nếu đây là mẫu cuối cùng và phiếu đang 'Đã lấy mẫu'.
                cmd.Parameters.Clear();
                cmd.CommandText = "SELECT COUNT(*) FROM dbo.MauXetNghiem WHERE MaPhieu = @p";
                cmd.Parameters.Add(Code("@p", maPhieu));
                if ((int)cmd.ExecuteScalar() == 0)
                {
                    cmd.CommandText = @"UPDATE dbo.PhieuXetNghiem
                        SET TrangThai = N'Chờ lấy mẫu'
                        WHERE MaPhieu = @p AND TrangThai = N'Đã lấy mẫu'";
                    cmd.ExecuteNonQuery();
                }

                tx.Commit();
            }
        }
    }
}
