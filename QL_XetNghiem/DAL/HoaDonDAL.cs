using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using QL_XetNghiem.Models;

namespace QL_XetNghiem.DAL
{
    internal static class HoaDonDAL
    {
        internal const string ChoThanhToan = "Chờ thanh toán";
        internal const string DaThanhToan = "Đã thanh toán";
        internal const string TienMat = "Tiền mặt";
        internal const string ChuyenKhoan = "Chuyển khoản";

        internal static readonly string[] PaymentMethods = { TienMat, ChuyenKhoan };

        private const string HoanThanh = "Hoàn thành";
        private const string DaTraKetQua = "Đã trả kết quả";

        private static SqlParameter Code(string name, string value)
        {
            return new SqlParameter(name, SqlDbType.VarChar, 12) { Value = value };
        }

        private static SqlParameter Money(string name, decimal value)
        {
            var p = new SqlParameter(name, SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = value };
            return p;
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
            if (user == null || (user.VaiTro != "Admin" && user.VaiTro != "TiepNhan"))
                throw new InvalidOperationException("Bạn không có quyền thực hiện thao tác trên hóa đơn.");
        }

        private static void ValidateDiscount(decimal giamGia, decimal tongTien)
        {
            if (giamGia < 0 || decimal.Round(giamGia, 2) != giamGia)
                throw new InvalidOperationException("Giảm giá phải là số không âm và tối đa 2 chữ số thập phân.");
            if (giamGia > tongTien)
                throw new InvalidOperationException("Giảm giá không được lớn hơn tổng tiền (" + tongTien.ToString("N2") + ").");
        }

        internal static DataTable Search(string keyword)
        {
            string literal = (keyword ?? string.Empty).Trim()
                .Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
            return Read(@"SELECT h.MaHD, h.MaPhieu, p.MaBN, b.HoTen AS TenBenhNhan,
                    h.TongTien, h.GiamGia, h.ThanhTien, h.PhuongThucThanhToan,
                    h.NgayThanhToan, h.MaNVThu, n.HoTen AS NhanVienThu,
                    h.TrangThai, p.TrangThai AS TrangThaiPhieu,
                    CAST(CASE WHEN h.TrangThai = N'Chờ thanh toán' THEN 1 ELSE 0 END AS bit) AS CoTheSua
                FROM dbo.HoaDon h
                JOIN dbo.PhieuXetNghiem p ON h.MaPhieu = p.MaPhieu
                JOIN dbo.BenhNhan b ON p.MaBN = b.MaBN
                LEFT JOIN dbo.NhanVien n ON h.MaNVThu = n.MaNV
                WHERE h.MaHD LIKE @k OR h.MaPhieu LIKE @k OR p.MaBN LIKE @k
                    OR b.HoTen LIKE @k OR h.TrangThai LIKE @k
                ORDER BY CASE WHEN h.TrangThai = N'Chờ thanh toán' THEN 0 ELSE 1 END,
                         h.MaHD DESC",
                new SqlParameter("@k", SqlDbType.NVarChar, -1) { Value = "%" + literal + "%" });
        }

        internal static DataTable EligibleSlips()
        {
            return Read(@"SELECT p.MaPhieu, p.NgayLap, p.MaBN, b.HoTen AS TenBenhNhan, p.TrangThai,
                    SUM(d.ThanhTien) AS TongTien,
                    p.MaPhieu + N' - ' + b.HoTen + N' (' + p.TrangThai + N')' AS HienThi
                FROM dbo.PhieuXetNghiem p
                JOIN dbo.BenhNhan b ON p.MaBN = b.MaBN
                JOIN dbo.ChiTietPhieuXetNghiem d ON p.MaPhieu = d.MaPhieu
                WHERE p.TrangThai IN (N'Hoàn thành', N'Đã trả kết quả')
                  AND NOT EXISTS (SELECT 1 FROM dbo.HoaDon h WHERE h.MaPhieu = p.MaPhieu)
                GROUP BY p.MaPhieu, p.NgayLap, p.MaBN, b.HoTen, p.TrangThai
                ORDER BY p.NgayLap DESC, p.MaPhieu DESC");
        }

        internal static DataTable SlipDetails(string maPhieu)
        {
            if (string.IsNullOrEmpty(maPhieu))
                return new DataTable();
            return Read(@"SELECT d.MaXN, x.TenXN, x.NhomXN, d.SoLuong, d.DonGia, d.ThanhTien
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

        internal static string Create(string maPhieu, decimal giamGia)
        {
            EnsureAuthorized();
            if (string.IsNullOrEmpty(maPhieu))
                throw new InvalidOperationException("Vui lòng chọn phiếu xét nghiệm.");

            using (var cn = Database.OpenConnection())
            using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
            using (var cmd = cn.CreateCommand())
            {
                cmd.Transaction = tx;

                // 1. Kiểm tra phiếu tồn tại và đủ điều kiện (Phương án B).
                cmd.CommandText = @"SELECT TrangThai FROM dbo.PhieuXetNghiem WITH (UPDLOCK, HOLDLOCK) WHERE MaPhieu = @p";
                cmd.Parameters.Add(Code("@p", maPhieu));
                var statusObj = cmd.ExecuteScalar();
                if (statusObj == null || statusObj == DBNull.Value)
                    throw new InvalidOperationException("Phiếu xét nghiệm không tồn tại.");
                string slipStatus = (string)statusObj;
                if (slipStatus != HoanThanh && slipStatus != DaTraKetQua)
                    throw new InvalidOperationException("Chỉ được tạo hóa đơn khi phiếu ở trạng thái Hoàn thành hoặc Đã trả kết quả.");

                // 2. Chống tạo trùng hóa đơn cho cùng phiếu.
                cmd.Parameters.Clear();
                cmd.CommandText = "SELECT COUNT(*) FROM dbo.HoaDon WITH (UPDLOCK, HOLDLOCK) WHERE MaPhieu = @p";
                cmd.Parameters.Add(Code("@p", maPhieu));
                if ((int)cmd.ExecuteScalar() > 0)
                    throw new InvalidOperationException("Phiếu xét nghiệm này đã có hóa đơn.");

                // 3. Tính TongTien trực tiếp từ ChiTietPhieuXetNghiem.
                cmd.Parameters.Clear();
                cmd.CommandText = @"SELECT COUNT(*), ISNULL(SUM(ThanhTien), 0)
                    FROM dbo.ChiTietPhieuXetNghiem WITH (HOLDLOCK)
                    WHERE MaPhieu = @p";
                cmd.Parameters.Add(Code("@p", maPhieu));
                int detailCount;
                decimal tongTien;
                using (var reader = cmd.ExecuteReader())
                {
                    reader.Read();
                    detailCount = reader.GetInt32(0);
                    tongTien = reader.GetDecimal(1);
                }
                if (detailCount == 0)
                    throw new InvalidOperationException("Phiếu xét nghiệm chưa có chi tiết xét nghiệm nào.");

                ValidateDiscount(giamGia, tongTien);

                // 4. Sinh mã tự động dạng HD01, HD02, ...
                cmd.Parameters.Clear();
                cmd.CommandText = @"SELECT ISNULL(MAX(TRY_CONVERT(bigint, SUBSTRING(MaHD, 3, 10))), 0) + 1
                    FROM dbo.HoaDon WITH (TABLOCKX, HOLDLOCK)
                    WHERE MaHD LIKE 'HD[0-9]%' AND SUBSTRING(MaHD, 3, 10) NOT LIKE '%[^0-9]%'";
                string maHD = "HD" + ((long)cmd.ExecuteScalar()).ToString("D2", CultureInfo.InvariantCulture);
                if (maHD.Length > 12)
                    throw new InvalidOperationException("Đã hết mã hóa đơn.");

                // 5. Thêm hóa đơn ở trạng thái 'Chờ thanh toán' (3 cột thanh toán để NULL).
                cmd.CommandText = @"INSERT dbo.HoaDon (MaHD, MaPhieu, TongTien, GiamGia, TrangThai)
                    VALUES (@hd, @p, @tong, @giam, N'Chờ thanh toán')";
                cmd.Parameters.Add(Code("@hd", maHD));
                cmd.Parameters.Add(Code("@p", maPhieu));
                cmd.Parameters.Add(Money("@tong", tongTien));
                cmd.Parameters.Add(Money("@giam", giamGia));
                cmd.ExecuteNonQuery();

                tx.Commit();
                return maHD;
            }
        }

        internal static void UpdateDiscount(string maHD, decimal giamGia, decimal oldGiamGia)
        {
            EnsureAuthorized();
            if (string.IsNullOrEmpty(maHD))
                throw new InvalidOperationException("Vui lòng chọn hóa đơn cần sửa.");

            using (var cn = Database.OpenConnection())
            using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
            using (var cmd = cn.CreateCommand())
            {
                cmd.Transaction = tx;

                cmd.CommandText = @"SELECT TongTien, TrangThai FROM dbo.HoaDon WITH (UPDLOCK, HOLDLOCK) WHERE MaHD = @hd";
                cmd.Parameters.Add(Code("@hd", maHD));
                decimal tongTien;
                string status;
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        throw new InvalidOperationException("Hóa đơn không tồn tại hoặc đã bị xóa.");
                    tongTien = reader.GetDecimal(0);
                    status = reader.GetString(1);
                }

                if (status != ChoThanhToan)
                    throw new InvalidOperationException("Không thể sửa giảm giá vì hóa đơn đã thanh toán.");

                ValidateDiscount(giamGia, tongTien);

                cmd.Parameters.Clear();
                cmd.CommandText = @"UPDATE dbo.HoaDon
                    SET GiamGia = @giam
                    WHERE MaHD = @hd AND TrangThai = N'Chờ thanh toán' AND GiamGia = @oldGiam";
                cmd.Parameters.Add(Code("@hd", maHD));
                cmd.Parameters.Add(Money("@giam", giamGia));
                cmd.Parameters.Add(Money("@oldGiam", oldGiamGia));
                if (cmd.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("Dữ liệu hóa đơn đã thay đổi. Vui lòng hủy thao tác và tải lại.");

                tx.Commit();
            }
        }

        internal static void Pay(string maHD, string phuongThuc, string maNVThu, DateTime ngayThanhToan, decimal expectedGiamGia)
        {
            EnsureAuthorized();
            if (string.IsNullOrEmpty(maHD))
                throw new InvalidOperationException("Vui lòng chọn hóa đơn cần thanh toán.");
            if (string.IsNullOrEmpty(phuongThuc) || !PaymentMethods.Contains(phuongThuc))
                throw new InvalidOperationException("Vui lòng chọn phương thức thanh toán hợp lệ (Tiền mặt hoặc Chuyển khoản).");
            if (string.IsNullOrEmpty(maNVThu))
                throw new InvalidOperationException("Vui lòng chọn nhân viên thu tiền.");

            using (var cn = Database.OpenConnection())
            using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
            using (var cmd = cn.CreateCommand())
            {
                cmd.Transaction = tx;

                cmd.CommandText = @"SELECT h.TrangThai, p.NgayLap
                    FROM dbo.HoaDon h WITH (UPDLOCK, HOLDLOCK)
                    JOIN dbo.PhieuXetNghiem p ON h.MaPhieu = p.MaPhieu
                    WHERE h.MaHD = @hd";
                cmd.Parameters.Add(Code("@hd", maHD));
                string status;
                DateTime slipDate;
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        throw new InvalidOperationException("Hóa đơn không tồn tại hoặc đã bị xóa.");
                    status = reader.GetString(0);
                    slipDate = reader.GetDateTime(1);
                }

                if (status != ChoThanhToan)
                    throw new InvalidOperationException("Hóa đơn này đã được thanh toán, không thể thanh toán lại.");

                if (ngayThanhToan < slipDate)
                    throw new InvalidOperationException("Ngày thanh toán không được trước ngày lập phiếu (" + slipDate.ToString("dd/MM/yyyy HH:mm") + ").");
                if (ngayThanhToan > DateTime.Now.AddMinutes(5))
                    throw new InvalidOperationException("Ngày thanh toán không được lớn hơn thời điểm hiện tại.");

                cmd.Parameters.Clear();
                cmd.CommandText = "SELECT COUNT(*) FROM dbo.NhanVien WHERE MaNV = @nv AND TrangThai = 1";
                cmd.Parameters.Add(Code("@nv", maNVThu));
                if ((int)cmd.ExecuteScalar() != 1)
                    throw new InvalidOperationException("Nhân viên thu tiền không tồn tại hoặc đã ngừng hoạt động.");

                cmd.Parameters.Clear();
                cmd.CommandText = @"UPDATE dbo.HoaDon
                    SET TrangThai = N'Đã thanh toán',
                        NgayThanhToan = @ngay,
                        MaNVThu = @nv,
                        PhuongThucThanhToan = @pt
                    WHERE MaHD = @hd
                      AND TrangThai = N'Chờ thanh toán'
                      AND GiamGia = @oldGiam";
                cmd.Parameters.Add(Code("@hd", maHD));
                cmd.Parameters.Add("@ngay", SqlDbType.DateTime).Value = ngayThanhToan;
                cmd.Parameters.Add(Code("@nv", maNVThu));
                cmd.Parameters.Add("@pt", SqlDbType.NVarChar, 25).Value = phuongThuc;
                cmd.Parameters.Add(Money("@oldGiam", expectedGiamGia));

                if (cmd.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("Dữ liệu hóa đơn đã thay đổi hoặc đã thanh toán. Vui lòng tải lại danh sách.");

                tx.Commit();
            }
        }

        internal static void Delete(string maHD)
        {
            EnsureAuthorized();
            if (string.IsNullOrEmpty(maHD))
                throw new InvalidOperationException("Vui lòng chọn hóa đơn cần xóa.");

            using (var cn = Database.OpenConnection())
            using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
            using (var cmd = cn.CreateCommand())
            {
                cmd.Transaction = tx;

                cmd.CommandText = "SELECT TrangThai FROM dbo.HoaDon WITH (UPDLOCK, HOLDLOCK) WHERE MaHD = @hd";
                cmd.Parameters.Add(Code("@hd", maHD));
                var statusObj = cmd.ExecuteScalar();
                if (statusObj == null || statusObj == DBNull.Value)
                    throw new InvalidOperationException("Hóa đơn không tồn tại hoặc đã bị xóa.");
                if ((string)statusObj != ChoThanhToan)
                    throw new InvalidOperationException("Không thể xóa hóa đơn đã thanh toán.");

                cmd.Parameters.Clear();
                cmd.CommandText = "DELETE FROM dbo.HoaDon WHERE MaHD = @hd AND TrangThai = N'Chờ thanh toán'";
                cmd.Parameters.Add(Code("@hd", maHD));
                if (cmd.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("Hóa đơn đã thay đổi trạng thái, không thể xóa.");

                tx.Commit();
            }
        }
    }
}
