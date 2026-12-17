using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using QL_XetNghiem.Models;

namespace QL_XetNghiem.DAL
{
    internal static class ThongKeDAL
    {
        internal sealed class OverviewStats
        {
            public bool HasDateFilter { get; set; }
            public int? TongBenhNhan { get; set; }
            public int TongPhieu { get; set; }
            public int TongPhieuHoanThanh { get; set; }
            public int TongPhieuChuaHoanThanh { get; set; }
            public int? TongMau { get; set; }
            public int? TongKetQua { get; set; }
            public int? TongHoaDon { get; set; }
            public decimal? DoanhThuDaThu { get; set; }
            public decimal? TienChoThanhToan { get; set; }
        }

        private static string EnsureRole(params string[] allowedRoles)
        {
            var user = UserSession.Current;
            if (user == null || !allowedRoles.Contains(user.VaiTro))
                throw new InvalidOperationException("Bạn không có quyền xem thống kê này.");
            return user.VaiTro;
        }

        private static void NormalizeDateRange(DateTime? tuNgay, DateTime? denNgay, out DateTime? fromDate, out DateTime? toExclusive)
        {
            if (tuNgay.HasValue && denNgay.HasValue && tuNgay.Value.Date > denNgay.Value.Date)
                throw new InvalidOperationException("Ngày bắt đầu không được lớn hơn ngày kết thúc.");

            fromDate = tuNgay.HasValue ? tuNgay.Value.Date : (DateTime?)null;
            toExclusive = denNgay.HasValue ? denNgay.Value.Date.AddDays(1) : (DateTime?)null;
        }

        private static SqlParameter[] DateParams(DateTime? fromDate, DateTime? toExclusive)
        {
            return new[]
            {
                new SqlParameter("@tu", SqlDbType.DateTime) { Value = (object)fromDate ?? DBNull.Value },
                new SqlParameter("@den", SqlDbType.DateTime) { Value = (object)toExclusive ?? DBNull.Value }
            };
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

        private static T Scalar<T>(SqlConnection cn, string sql, params SqlParameter[] parameters)
        {
            using (var cmd = new SqlCommand(sql, cn))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);
                object val = cmd.ExecuteScalar();
                return val == null || val == DBNull.Value ? default(T) : (T)Convert.ChangeType(val, typeof(T));
            }
        }

        internal static OverviewStats GetOverview(DateTime? tuNgay, DateTime? denNgay)
        {
            string role = EnsureRole("Admin", "TiepNhan", "XetNghiem");
            DateTime? fromDate, toExclusive;
            NormalizeDateRange(tuNgay, denNgay, out fromDate, out toExclusive);

            bool admin = role == "Admin";
            bool reception = role == "TiepNhan";
            bool lab = role == "XetNghiem";
            bool hasFilter = fromDate.HasValue || toExclusive.HasValue;

            var stats = new OverviewStats { HasDateFilter = hasFilter };

            using (var cn = Database.OpenConnection())
            {
                // Phiếu xét nghiệm: cả 3 vai trò đều được xem.
                const string sqlSlips = @"SELECT
                    COUNT(*) AS TongPhieu,
                    ISNULL(SUM(CASE WHEN TrangThai IN (N'Hoàn thành', N'Đã trả kết quả') THEN 1 ELSE 0 END), 0) AS HoanThanh,
                    ISNULL(SUM(CASE WHEN TrangThai NOT IN (N'Hoàn thành', N'Đã trả kết quả') THEN 1 ELSE 0 END), 0) AS ChuaHoanThanh
                    FROM dbo.PhieuXetNghiem
                    WHERE (@tu IS NULL OR NgayLap >= @tu) AND (@den IS NULL OR NgayLap < @den)";
                using (var cmd = new SqlCommand(sqlSlips, cn))
                {
                    cmd.Parameters.AddRange(DateParams(fromDate, toExclusive));
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            stats.TongPhieu = r.GetInt32(0);
                            stats.TongPhieuHoanThanh = r.GetInt32(1);
                            stats.TongPhieuChuaHoanThanh = r.GetInt32(2);
                        }
                    }
                }

                // Bệnh nhân & Hóa đơn & Doanh thu: chỉ Admin và TiepNhan.
                if (admin || reception)
                {
                    if (!hasFilter)
                    {
                        stats.TongBenhNhan = Scalar<int>(cn, "SELECT COUNT(*) FROM dbo.BenhNhan");
                    }
                    else
                    {
                        stats.TongBenhNhan = Scalar<int>(cn,
                            @"SELECT COUNT(DISTINCT MaBN) FROM dbo.PhieuXetNghiem
                              WHERE (@tu IS NULL OR NgayLap >= @tu) AND (@den IS NULL OR NgayLap < @den)",
                            DateParams(fromDate, toExclusive));
                    }

                    stats.TongHoaDon = Scalar<int>(cn,
                        @"SELECT COUNT(*)
                          FROM dbo.HoaDon h
                          JOIN dbo.PhieuXetNghiem p ON h.MaPhieu = p.MaPhieu
                          WHERE (h.TrangThai = N'Đã thanh toán' AND (@tu IS NULL OR h.NgayThanhToan >= @tu) AND (@den IS NULL OR h.NgayThanhToan < @den))
                             OR (h.TrangThai = N'Chờ thanh toán' AND (@tu IS NULL OR p.NgayLap >= @tu) AND (@den IS NULL OR p.NgayLap < @den))",
                        DateParams(fromDate, toExclusive));

                    stats.DoanhThuDaThu = Scalar<decimal>(cn,
                        @"SELECT ISNULL(SUM(ThanhTien), 0)
                          FROM dbo.HoaDon
                          WHERE TrangThai = N'Đã thanh toán'
                            AND (@tu IS NULL OR NgayThanhToan >= @tu)
                            AND (@den IS NULL OR NgayThanhToan < @den)",
                        DateParams(fromDate, toExclusive));

                    stats.TienChoThanhToan = Scalar<decimal>(cn,
                        @"SELECT ISNULL(SUM(h.ThanhTien), 0)
                          FROM dbo.HoaDon h
                          JOIN dbo.PhieuXetNghiem p ON h.MaPhieu = p.MaPhieu
                          WHERE h.TrangThai = N'Chờ thanh toán'
                            AND (@tu IS NULL OR p.NgayLap >= @tu)
                            AND (@den IS NULL OR p.NgayLap < @den)",
                        DateParams(fromDate, toExclusive));
                }

                // Mẫu & Kết quả: chỉ Admin và XetNghiem.
                if (admin || lab)
                {
                    stats.TongMau = Scalar<int>(cn,
                        @"SELECT COUNT(*) FROM dbo.MauXetNghiem
                          WHERE (@tu IS NULL OR ThoiGianLayMau >= @tu) AND (@den IS NULL OR ThoiGianLayMau < @den)",
                        DateParams(fromDate, toExclusive));

                    stats.TongKetQua = Scalar<int>(cn,
                        @"SELECT COUNT(*) FROM dbo.KetQuaXetNghiem
                          WHERE (@tu IS NULL OR NgayThucHien >= @tu) AND (@den IS NULL OR NgayThucHien < @den)",
                        DateParams(fromDate, toExclusive));
                }
            }

            return stats;
        }

        internal static DataTable GetSlipStatsByStatus(DateTime? tuNgay, DateTime? denNgay)
        {
            EnsureRole("Admin", "TiepNhan", "XetNghiem");
            DateTime? fromDate, toExclusive;
            NormalizeDateRange(tuNgay, denNgay, out fromDate, out toExclusive);

            return Read(@"SELECT TrangThai, COUNT(*) AS SoLuong
                FROM dbo.PhieuXetNghiem
                WHERE (@tu IS NULL OR NgayLap >= @tu) AND (@den IS NULL OR NgayLap < @den)
                GROUP BY TrangThai
                ORDER BY SoLuong DESC, TrangThai",
                DateParams(fromDate, toExclusive));
        }

        internal static DataTable GetSlipStatsByDate(DateTime? tuNgay, DateTime? denNgay)
        {
            EnsureRole("Admin", "TiepNhan", "XetNghiem");
            DateTime? fromDate, toExclusive;
            NormalizeDateRange(tuNgay, denNgay, out fromDate, out toExclusive);

            return Read(@"SELECT CONVERT(date, NgayLap) AS Ngay,
                    COUNT(*) AS TongPhieu,
                    ISNULL(SUM(CASE WHEN TrangThai IN (N'Hoàn thành', N'Đã trả kết quả') THEN 1 ELSE 0 END), 0) AS HoanThanh,
                    ISNULL(SUM(CASE WHEN TrangThai NOT IN (N'Hoàn thành', N'Đã trả kết quả') THEN 1 ELSE 0 END), 0) AS ChuaHoanThanh
                FROM dbo.PhieuXetNghiem
                WHERE (@tu IS NULL OR NgayLap >= @tu) AND (@den IS NULL OR NgayLap < @den)
                GROUP BY CONVERT(date, NgayLap)
                ORDER BY Ngay DESC",
                DateParams(fromDate, toExclusive));
        }

        internal static DataTable GetTestUsageStats(DateTime? tuNgay, DateTime? denNgay)
        {
            EnsureRole("Admin", "XetNghiem");
            DateTime? fromDate, toExclusive;
            NormalizeDateRange(tuNgay, denNgay, out fromDate, out toExclusive);

            return Read(@"SELECT x.MaXN, x.TenXN, x.NhomXN,
                    ISNULL(SUM(CASE WHEN p.MaPhieu IS NOT NULL THEN d.SoLuong ELSE 0 END), 0) AS SoLuot,
                    COUNT(DISTINCT p.MaPhieu) AS SoPhieu
                FROM dbo.LoaiXetNghiem x
                LEFT JOIN dbo.ChiTietPhieuXetNghiem d ON x.MaXN = d.MaXN
                LEFT JOIN dbo.PhieuXetNghiem p ON d.MaPhieu = p.MaPhieu
                    AND (@tu IS NULL OR p.NgayLap >= @tu)
                    AND (@den IS NULL OR p.NgayLap < @den)
                GROUP BY x.MaXN, x.TenXN, x.NhomXN
                ORDER BY SoLuot DESC, x.MaXN",
                DateParams(fromDate, toExclusive));
        }

        internal static DataTable GetSampleStatsByStatus(DateTime? tuNgay, DateTime? denNgay)
        {
            EnsureRole("Admin", "XetNghiem");
            DateTime? fromDate, toExclusive;
            NormalizeDateRange(tuNgay, denNgay, out fromDate, out toExclusive);

            return Read(@"SELECT TrangThai, COUNT(*) AS SoLuong
                FROM dbo.MauXetNghiem
                WHERE (@tu IS NULL OR ThoiGianLayMau >= @tu) AND (@den IS NULL OR ThoiGianLayMau < @den)
                GROUP BY TrangThai
                ORDER BY SoLuong DESC, TrangThai",
                DateParams(fromDate, toExclusive));
        }

        internal static DataTable GetRevenueSummary(DateTime? tuNgay, DateTime? denNgay)
        {
            EnsureRole("Admin", "TiepNhan");
            DateTime? fromDate, toExclusive;
            NormalizeDateRange(tuNgay, denNgay, out fromDate, out toExclusive);

            return Read(@"SELECT N'Đã thanh toán' AS TrangThai,
                    COUNT(*) AS SoHoaDon,
                    ISNULL(SUM(TongTien), 0) AS TongTruocGiam,
                    ISNULL(SUM(GiamGia), 0) AS TongGiamGia,
                    ISNULL(SUM(ThanhTien), 0) AS TongThanhTien
                FROM dbo.HoaDon
                WHERE TrangThai = N'Đã thanh toán'
                  AND (@tu IS NULL OR NgayThanhToan >= @tu)
                  AND (@den IS NULL OR NgayThanhToan < @den)
                UNION ALL
                SELECT N'Chờ thanh toán' AS TrangThai,
                    COUNT(*) AS SoHoaDon,
                    ISNULL(SUM(h.TongTien), 0) AS TongTruocGiam,
                    ISNULL(SUM(h.GiamGia), 0) AS TongGiamGia,
                    ISNULL(SUM(h.ThanhTien), 0) AS TongThanhTien
                FROM dbo.HoaDon h
                JOIN dbo.PhieuXetNghiem p ON h.MaPhieu = p.MaPhieu
                WHERE h.TrangThai = N'Chờ thanh toán'
                  AND (@tu IS NULL OR p.NgayLap >= @tu)
                  AND (@den IS NULL OR p.NgayLap < @den)",
                DateParams(fromDate, toExclusive));
        }

        internal static DataTable GetRevenueByDate(DateTime? tuNgay, DateTime? denNgay)
        {
            EnsureRole("Admin", "TiepNhan");
            DateTime? fromDate, toExclusive;
            NormalizeDateRange(tuNgay, denNgay, out fromDate, out toExclusive);

            return Read(@"SELECT CONVERT(date, NgayThanhToan) AS Ngay,
                    COUNT(*) AS SoHoaDon,
                    ISNULL(SUM(TongTien), 0) AS TongTruocGiam,
                    ISNULL(SUM(GiamGia), 0) AS TongGiamGia,
                    ISNULL(SUM(ThanhTien), 0) AS ThucThu
                FROM dbo.HoaDon
                WHERE TrangThai = N'Đã thanh toán'
                  AND (@tu IS NULL OR NgayThanhToan >= @tu)
                  AND (@den IS NULL OR NgayThanhToan < @den)
                GROUP BY CONVERT(date, NgayThanhToan)
                ORDER BY Ngay DESC",
                DateParams(fromDate, toExclusive));
        }
    }
}
