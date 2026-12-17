using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using QL_XetNghiem.Models;

namespace QL_XetNghiem.DAL
{
    internal static class TraCuuDAL
    {
        internal static readonly string[] SlipStatuses =
        {
            "Chờ lấy mẫu",
            "Đã lấy mẫu",
            "Đang xét nghiệm",
            "Hoàn thành",
            "Đã trả kết quả"
        };

        internal static readonly string[] SampleStatuses =
        {
            "Đã lấy",
            "Đang xử lý",
            "Đã xử lý",
            "Không đạt"
        };

        internal static readonly string[] InvoiceStatuses =
        {
            "Chờ thanh toán",
            "Đã thanh toán"
        };

        private static void EnsureRole(params string[] allowedRoles)
        {
            var user = UserSession.Current;
            if (user == null || !allowedRoles.Contains(user.VaiTro))
                throw new InvalidOperationException("Bạn không có quyền tra cứu dữ liệu này.");
        }

        private static string EscapeLike(string keyword)
        {
            return (keyword ?? string.Empty).Trim()
                .Replace("[", "[[]")
                .Replace("%", "[%]")
                .Replace("_", "[_]");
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

        internal static DataTable SearchPatients(string keyword)
        {
            EnsureRole("Admin", "TiepNhan");
            string pattern = "%" + EscapeLike(keyword) + "%";
            return Read(@"SELECT MaBN, HoTen, NgaySinh, GioiTinh, SDT, DiaChi, CCCD, GhiChu
                FROM dbo.BenhNhan
                WHERE MaBN LIKE @k OR HoTen LIKE @k OR ISNULL(SDT, '') LIKE @k OR ISNULL(CCCD, '') LIKE @k
                ORDER BY MaBN",
                new SqlParameter("@k", SqlDbType.NVarChar, -1) { Value = pattern });
        }

        internal static DataTable SearchSlips(string keyword, string trangThai, DateTime? tuNgay, DateTime? denNgay)
        {
            EnsureRole("Admin", "TiepNhan", "XetNghiem");
            if (tuNgay.HasValue && denNgay.HasValue && tuNgay.Value.Date > denNgay.Value.Date)
                throw new InvalidOperationException("Ngày bắt đầu không được lớn hơn ngày kết thúc.");

            string pattern = "%" + EscapeLike(keyword) + "%";
            string statusFilter = string.IsNullOrWhiteSpace(trangThai) ? null : trangThai.Trim();
            DateTime? fromDate = tuNgay.HasValue ? tuNgay.Value.Date : (DateTime?)null;
            DateTime? toDateExclusive = denNgay.HasValue ? denNgay.Value.Date.AddDays(1) : (DateTime?)null;

            return Read(@"SELECT p.MaPhieu, p.NgayLap, p.MaBN, b.HoTen AS TenBenhNhan,
                    p.MaNVLap, n.HoTen AS NguoiLap, p.TrangThai, p.GhiChu
                FROM dbo.PhieuXetNghiem p
                JOIN dbo.BenhNhan b ON p.MaBN = b.MaBN
                JOIN dbo.NhanVien n ON p.MaNVLap = n.MaNV
                WHERE (p.MaPhieu LIKE @k OR p.MaBN LIKE @k OR b.HoTen LIKE @k)
                  AND (@tt IS NULL OR p.TrangThai = @tt)
                  AND (@tu IS NULL OR p.NgayLap >= @tu)
                  AND (@den IS NULL OR p.NgayLap < @den)
                ORDER BY p.NgayLap DESC, p.MaPhieu DESC",
                new SqlParameter("@k", SqlDbType.NVarChar, -1) { Value = pattern },
                new SqlParameter("@tt", SqlDbType.NVarChar, 30) { Value = (object)statusFilter ?? DBNull.Value },
                new SqlParameter("@tu", SqlDbType.DateTime) { Value = (object)fromDate ?? DBNull.Value },
                new SqlParameter("@den", SqlDbType.DateTime) { Value = (object)toDateExclusive ?? DBNull.Value });
        }

        internal static DataTable GetSlipDetails(string maPhieu)
        {
            EnsureRole("Admin", "TiepNhan", "XetNghiem");
            if (string.IsNullOrEmpty(maPhieu))
                return new DataTable();

            return Read(@"SELECT d.MaXN, x.TenXN, x.NhomXN, x.LoaiMau, d.SoLuong, d.DonGia, d.ThanhTien
                FROM dbo.ChiTietPhieuXetNghiem d
                JOIN dbo.LoaiXetNghiem x ON d.MaXN = x.MaXN
                WHERE d.MaPhieu = @p
                ORDER BY d.MaXN",
                new SqlParameter("@p", SqlDbType.VarChar, 12) { Value = maPhieu });
        }

        internal static DataTable SearchSamples(string keyword, string trangThai)
        {
            EnsureRole("Admin", "XetNghiem");
            string pattern = "%" + EscapeLike(keyword) + "%";
            string statusFilter = string.IsNullOrWhiteSpace(trangThai) ? null : trangThai.Trim();

            return Read(@"SELECT m.MaMau, m.MaPhieu, p.MaBN, b.HoTen AS TenBenhNhan,
                    m.LoaiMau, m.ThoiGianLayMau, m.MaNVLayMau, n.HoTen AS NhanVienLayMau,
                    m.TrangThai, m.GhiChu
                FROM dbo.MauXetNghiem m
                JOIN dbo.PhieuXetNghiem p ON m.MaPhieu = p.MaPhieu
                JOIN dbo.BenhNhan b ON p.MaBN = b.MaBN
                JOIN dbo.NhanVien n ON m.MaNVLayMau = n.MaNV
                WHERE (m.MaMau LIKE @k OR m.MaPhieu LIKE @k OR m.LoaiMau LIKE @k)
                  AND (@tt IS NULL OR m.TrangThai = @tt)
                ORDER BY m.ThoiGianLayMau DESC, m.MaMau DESC",
                new SqlParameter("@k", SqlDbType.NVarChar, -1) { Value = pattern },
                new SqlParameter("@tt", SqlDbType.NVarChar, 30) { Value = (object)statusFilter ?? DBNull.Value });
        }

        internal static DataTable SearchResults(string keyword)
        {
            EnsureRole("Admin", "XetNghiem");
            string pattern = "%" + EscapeLike(keyword) + "%";

            return Read(@"SELECT k.MaKQ, k.MaPhieu, p.MaBN, b.HoTen AS TenBenhNhan,
                    k.MaMau, m.LoaiMau, k.MaXN, x.TenXN,
                    k.KetQua, k.DonVi, k.GiaTriThamChieu,
                    k.MaNVThucHien, n.HoTen AS NhanVienThucHien,
                    k.NgayThucHien, k.GhiChu
                FROM dbo.KetQuaXetNghiem k
                JOIN dbo.PhieuXetNghiem p ON k.MaPhieu = p.MaPhieu
                JOIN dbo.BenhNhan b ON p.MaBN = b.MaBN
                JOIN dbo.LoaiXetNghiem x ON k.MaXN = x.MaXN
                JOIN dbo.MauXetNghiem m ON k.MaPhieu = m.MaPhieu AND k.MaMau = m.MaMau
                JOIN dbo.NhanVien n ON k.MaNVThucHien = n.MaNV
                WHERE k.MaKQ LIKE @k OR k.MaPhieu LIKE @k OR k.MaXN LIKE @k
                    OR x.TenXN LIKE @k OR k.KetQua LIKE @k
                ORDER BY k.NgayThucHien DESC, k.MaKQ DESC",
                new SqlParameter("@k", SqlDbType.NVarChar, -1) { Value = pattern });
        }

        internal static DataTable SearchInvoices(string keyword, string trangThai)
        {
            EnsureRole("Admin", "TiepNhan");
            string pattern = "%" + EscapeLike(keyword) + "%";
            string statusFilter = string.IsNullOrWhiteSpace(trangThai) ? null : trangThai.Trim();

            return Read(@"SELECT h.MaHD, h.MaPhieu, p.MaBN, b.HoTen AS TenBenhNhan,
                    h.TongTien, h.GiamGia, h.ThanhTien, h.TrangThai,
                    h.PhuongThucThanhToan, h.NgayThanhToan,
                    h.MaNVThu, n.HoTen AS NhanVienThu
                FROM dbo.HoaDon h
                JOIN dbo.PhieuXetNghiem p ON h.MaPhieu = p.MaPhieu
                JOIN dbo.BenhNhan b ON p.MaBN = b.MaBN
                LEFT JOIN dbo.NhanVien n ON h.MaNVThu = n.MaNV
                WHERE (h.MaHD LIKE @k OR h.MaPhieu LIKE @k OR p.MaBN LIKE @k OR b.HoTen LIKE @k)
                  AND (@tt IS NULL OR h.TrangThai = @tt)
                ORDER BY CASE WHEN h.TrangThai = N'Chờ thanh toán' THEN 0 ELSE 1 END,
                         h.MaHD DESC",
                new SqlParameter("@k", SqlDbType.NVarChar, -1) { Value = pattern },
                new SqlParameter("@tt", SqlDbType.NVarChar, 25) { Value = (object)statusFilter ?? DBNull.Value });
        }
    }
}
