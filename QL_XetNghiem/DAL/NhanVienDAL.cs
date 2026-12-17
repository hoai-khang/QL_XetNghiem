using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using QL_XetNghiem.Models;

namespace QL_XetNghiem.DAL
{
    internal static class NhanVienDAL
    {
        public static DataTable TimKiem(string keyword)
        {
            const string sql = @"SELECT MaNV, HoTen, NgaySinh, GioiTinh, SDT, ChucVu, TrangThai
                FROM dbo.NhanVien WHERE MaNV LIKE @k OR HoTen LIKE @k OR SDT LIKE @k OR ChucVu LIKE @k
                ORDER BY MaNV";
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
            using (var cmd = new SqlCommand("SELECT COUNT(*) FROM dbo.NhanVien WHERE MaNV=@ma", cn))
            {
                cmd.Parameters.Add("@ma", SqlDbType.VarChar, 12).Value = ma;
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public static bool CoThamChieu(string ma)
        {
            const string sql = @"SELECT CASE WHEN EXISTS (SELECT 1 FROM dbo.TaiKhoan WHERE MaNV=@ma)
                OR EXISTS (SELECT 1 FROM dbo.PhieuXetNghiem WHERE MaNVLap=@ma)
                OR EXISTS (SELECT 1 FROM dbo.MauXetNghiem WHERE MaNVLayMau=@ma)
                OR EXISTS (SELECT 1 FROM dbo.KetQuaXetNghiem WHERE MaNVThucHien=@ma)
                OR EXISTS (SELECT 1 FROM dbo.HoaDon WHERE MaNVThu=@ma) THEN 1 ELSE 0 END";
            using (var cn = Database.OpenConnection())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.Add("@ma", SqlDbType.VarChar, 12).Value = ma;
                return (int)cmd.ExecuteScalar() == 1;
            }
        }

        public static string Them(NhanVien nv)
        {
            // Giữ khóa đến khi cả việc cấp mã và thêm hồ sơ đã hoàn tất.
            const string next = @"SELECT ISNULL(MAX(TRY_CONVERT(bigint, SUBSTRING(MaNV,3,10))),0)+1
                FROM dbo.NhanVien WITH (TABLOCKX, HOLDLOCK)
                WHERE MaNV LIKE 'NV[0-9]%' AND SUBSTRING(MaNV,3,10) NOT LIKE '%[^0-9]%'";
            using (var cn = Database.OpenConnection())
            using (var tx = cn.BeginTransaction())
            using (var id = new SqlCommand(next, cn, tx))
            using (var cmd = new SqlCommand(@"INSERT dbo.NhanVien
                (MaNV,HoTen,NgaySinh,GioiTinh,SDT,ChucVu,TrangThai)
                VALUES (@ma,@ten,@sinh,@gt,@sdt,@cv,@tt)", cn, tx))
            {
                string ma = "NV" + ((long)id.ExecuteScalar()).ToString("D2", CultureInfo.InvariantCulture);
                if (ma.Length > 12) throw new InvalidOperationException("Đã hết mã nhân viên.");
                Bind(cmd, nv, ma);
                cmd.ExecuteNonQuery();
                tx.Commit();
                return ma;
            }
        }

        public static bool Sua(NhanVien nv)
        {
            const string sql = @"UPDATE dbo.NhanVien SET HoTen=@ten, NgaySinh=@sinh, GioiTinh=@gt,
                SDT=@sdt, ChucVu=@cv, TrangThai=@tt WHERE MaNV=@ma";
            using (var cn = Database.OpenConnection())
            using (var cmd = new SqlCommand(sql, cn))
            {
                Bind(cmd, nv, nv.MaNV);
                return cmd.ExecuteNonQuery() == 1;
            }
        }

        public static bool Xoa(string ma)
        {
            using (var cn = Database.OpenConnection())
            using (var cmd = new SqlCommand("DELETE FROM dbo.NhanVien WHERE MaNV=@ma", cn))
            {
                cmd.Parameters.Add("@ma", SqlDbType.VarChar, 12).Value = ma;
                return cmd.ExecuteNonQuery() == 1;
            }
        }

        private static void Bind(SqlCommand cmd, NhanVien nv, string ma)
        {
            cmd.Parameters.Add("@ma", SqlDbType.VarChar, 12).Value = ma;
            cmd.Parameters.Add("@ten", SqlDbType.NVarChar, 100).Value = nv.HoTen;
            cmd.Parameters.Add("@sinh", SqlDbType.Date).Value = (object)nv.NgaySinh ?? DBNull.Value;
            cmd.Parameters.Add("@gt", SqlDbType.NVarChar, 15).Value = (object)nv.GioiTinh ?? DBNull.Value;
            cmd.Parameters.Add("@sdt", SqlDbType.VarChar, 20).Value = (object)nv.SDT ?? DBNull.Value;
            cmd.Parameters.Add("@cv", SqlDbType.NVarChar, 60).Value = nv.ChucVu;
            cmd.Parameters.Add("@tt", SqlDbType.Bit).Value = nv.TrangThai;
        }
    }
}
