using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using QL_XetNghiem.Models;

namespace QL_XetNghiem.DAL
{
    internal static class LoaiXetNghiemDAL
    {
        public static DataTable TimKiem(string keyword)
        {
            const string sql = @"SELECT MaXN, TenXN, NhomXN, LoaiMau, DonViTinh, GiaTriThamChieu,
                DonGia, ThoiGianDuKien, CASE WHEN TrangThai=1 THEN N'Hoạt động' ELSE N'Ngừng hoạt động' END AS TrangThai
                FROM dbo.LoaiXetNghiem WHERE MaXN LIKE @k OR TenXN LIKE @k OR NhomXN LIKE @k OR LoaiMau LIKE @k
                ORDER BY MaXN";
            using (var cn = Database.OpenConnection())
            using (var cmd = new SqlCommand(sql, cn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                string literal = keyword.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
                cmd.Parameters.Add("@k", SqlDbType.NVarChar, -1).Value = "%" + literal + "%";
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public static bool TonTaiMa(string ma)
        {
            using (var cn = Database.OpenConnection())
            using (var cmd = new SqlCommand("SELECT COUNT(*) FROM dbo.LoaiXetNghiem WHERE MaXN=@ma", cn))
            {
                cmd.Parameters.Add("@ma", SqlDbType.VarChar, 12).Value = ma;
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public static bool CoThamChieu(string ma)
        {
            const string sql = @"SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.ChiTietPhieuXetNghiem WHERE MaXN=@ma) THEN 1 ELSE 0 END";
            using (var cn = Database.OpenConnection())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.Add("@ma", SqlDbType.VarChar, 12).Value = ma;
                return (int)cmd.ExecuteScalar() == 1;
            }
        }

        public static string Them(LoaiXetNghiem xn)
        {
            // Giữ khóa đến khi cả việc cấp mã và thêm hồ sơ đã hoàn tất.
            const string next = @"SELECT ISNULL(MAX(TRY_CONVERT(bigint, SUBSTRING(MaXN,3,10))),0)+1
                FROM dbo.LoaiXetNghiem WITH (TABLOCKX, HOLDLOCK)
                WHERE MaXN LIKE 'XN[0-9]%' AND SUBSTRING(MaXN,3,10) NOT LIKE '%[^0-9]%'";
            using (var cn = Database.OpenConnection())
            using (var tx = cn.BeginTransaction())
            using (var id = new SqlCommand(next, cn, tx))
            using (var cmd = new SqlCommand(@"INSERT dbo.LoaiXetNghiem
                (MaXN,TenXN,NhomXN,LoaiMau,DonViTinh,GiaTriThamChieu,DonGia,ThoiGianDuKien,TrangThai)
                VALUES (@ma,@ten,@nhom,@mau,@dv,@tc,@gia,@phut,@tt)", cn, tx))
            {
                string ma = "XN" + ((long)id.ExecuteScalar()).ToString("D2", CultureInfo.InvariantCulture);
                if (ma.Length > 12) throw new InvalidOperationException("Đã hết mã loại xét nghiệm.");
                Bind(cmd, xn, ma);
                cmd.ExecuteNonQuery();
                tx.Commit();
                return ma;
            }
        }

        public static bool Sua(LoaiXetNghiem xn)
        {
            const string sql = @"UPDATE dbo.LoaiXetNghiem SET TenXN=@ten, NhomXN=@nhom, LoaiMau=@mau,
                DonViTinh=@dv, GiaTriThamChieu=@tc, DonGia=@gia, ThoiGianDuKien=@phut, TrangThai=@tt WHERE MaXN=@ma";
            using (var cn = Database.OpenConnection())
            using (var cmd = new SqlCommand(sql, cn))
            {
                Bind(cmd, xn, xn.MaXN);
                return cmd.ExecuteNonQuery() == 1;
            }
        }

        public static bool Xoa(string ma)
        {
            using (var cn = Database.OpenConnection())
            using (var cmd = new SqlCommand("DELETE FROM dbo.LoaiXetNghiem WHERE MaXN=@ma", cn))
            {
                cmd.Parameters.Add("@ma", SqlDbType.VarChar, 12).Value = ma;
                return cmd.ExecuteNonQuery() == 1;
            }
        }

        private static void Bind(SqlCommand cmd, LoaiXetNghiem xn, string ma)
        {
            cmd.Parameters.Add("@ma", SqlDbType.VarChar, 12).Value = ma;
            cmd.Parameters.Add("@ten", SqlDbType.NVarChar, 120).Value = xn.TenXN;
            cmd.Parameters.Add("@nhom", SqlDbType.NVarChar, 60).Value = xn.NhomXN;
            cmd.Parameters.Add("@mau", SqlDbType.NVarChar, 60).Value = xn.LoaiMau;
            cmd.Parameters.Add("@dv", SqlDbType.NVarChar, 30).Value = (object)xn.DonViTinh ?? DBNull.Value;
            cmd.Parameters.Add("@tc", SqlDbType.NVarChar, 100).Value = (object)xn.GiaTriThamChieu ?? DBNull.Value;
            var price = cmd.Parameters.Add("@gia", SqlDbType.Decimal);
            price.Precision = 18;
            price.Scale = 2;
            price.Value = xn.DonGia;
            cmd.Parameters.Add("@phut", SqlDbType.Int).Value = (object)xn.ThoiGianDuKien ?? DBNull.Value;
            cmd.Parameters.Add("@tt", SqlDbType.Bit).Value = xn.TrangThai;
        }
    }
}
