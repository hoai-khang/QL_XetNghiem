using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using QL_XetNghiem.Models;

namespace QL_XetNghiem.DAL
{
    internal static class BenhNhanDAL
    {
        public static DataTable TimKiem(string keyword)
        {
            const string sql = @"SELECT MaBN, HoTen, NgaySinh, GioiTinh, SDT, DiaChi, CCCD, GhiChu
                FROM dbo.BenhNhan WHERE MaBN LIKE @k OR HoTen LIKE @k OR SDT LIKE @k OR CCCD LIKE @k
                ORDER BY MaBN";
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
            using (var cmd = new SqlCommand("SELECT COUNT(*) FROM dbo.BenhNhan WHERE MaBN=@ma", cn))
            {
                cmd.Parameters.Add("@ma", SqlDbType.VarChar, 12).Value = ma;
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public static bool TrungCCCD(string cccd, string maHienTai)
        {
            if (cccd == null) return false;
            const string sql = "SELECT COUNT(*) FROM dbo.BenhNhan WHERE CCCD=@cccd AND (@ma IS NULL OR MaBN<>@ma)";
            using (var cn = Database.OpenConnection())
            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.Add("@cccd", SqlDbType.VarChar, 12).Value = cccd;
                cmd.Parameters.Add("@ma", SqlDbType.VarChar, 12).Value = (object)maHienTai ?? DBNull.Value;
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public static string Them(BenhNhan bn)
        {
            // Giữ khóa đến khi cả việc cấp mã và thêm hồ sơ đã hoàn tất.
            const string next = @"SELECT ISNULL(MAX(TRY_CONVERT(bigint, SUBSTRING(MaBN,3,10))),0)+1
                FROM dbo.BenhNhan WITH (TABLOCKX, HOLDLOCK)
                WHERE MaBN LIKE 'BN[0-9]%' AND SUBSTRING(MaBN,3,10) NOT LIKE '%[^0-9]%'";
            using (var cn = Database.OpenConnection())
            using (var tx = cn.BeginTransaction())
            using (var id = new SqlCommand(next, cn, tx))
            using (var cmd = new SqlCommand(@"INSERT dbo.BenhNhan
                (MaBN,HoTen,NgaySinh,GioiTinh,SDT,DiaChi,CCCD,GhiChu)
                VALUES (@ma,@ten,@sinh,@gt,@sdt,@dc,@cccd,@gc)", cn, tx))
            {
                string ma = "BN" + ((long)id.ExecuteScalar()).ToString("D2", CultureInfo.InvariantCulture);
                if (ma.Length > 12) throw new InvalidOperationException("Đã hết mã bệnh nhân.");
                Bind(cmd, bn, ma);
                cmd.ExecuteNonQuery();
                tx.Commit();
                return ma;
            }
        }

        public static bool Sua(BenhNhan bn)
        {
            const string sql = @"UPDATE dbo.BenhNhan SET HoTen=@ten, NgaySinh=@sinh, GioiTinh=@gt,
                SDT=@sdt, DiaChi=@dc, CCCD=@cccd, GhiChu=@gc WHERE MaBN=@ma";
            using (var cn = Database.OpenConnection())
            using (var cmd = new SqlCommand(sql, cn))
            {
                Bind(cmd, bn, bn.MaBN);
                return cmd.ExecuteNonQuery() == 1;
            }
        }

        public static bool Xoa(string ma)
        {
            using (var cn = Database.OpenConnection())
            using (var cmd = new SqlCommand("DELETE FROM dbo.BenhNhan WHERE MaBN=@ma", cn))
            {
                cmd.Parameters.Add("@ma", SqlDbType.VarChar, 12).Value = ma;
                return cmd.ExecuteNonQuery() == 1;
            }
        }

        private static void Bind(SqlCommand cmd, BenhNhan bn, string ma)
        {
            cmd.Parameters.Add("@ma", SqlDbType.VarChar, 12).Value = ma;
            cmd.Parameters.Add("@ten", SqlDbType.NVarChar, 100).Value = bn.HoTen;
            cmd.Parameters.Add("@sinh", SqlDbType.Date).Value = (object)bn.NgaySinh ?? DBNull.Value;
            cmd.Parameters.Add("@gt", SqlDbType.NVarChar, 15).Value = (object)bn.GioiTinh ?? DBNull.Value;
            cmd.Parameters.Add("@sdt", SqlDbType.VarChar, 20).Value = (object)bn.SDT ?? DBNull.Value;
            cmd.Parameters.Add("@dc", SqlDbType.NVarChar, 200).Value = (object)bn.DiaChi ?? DBNull.Value;
            cmd.Parameters.Add("@cccd", SqlDbType.VarChar, 12).Value = (object)bn.CCCD ?? DBNull.Value;
            cmd.Parameters.Add("@gc", SqlDbType.NVarChar, 250).Value = (object)bn.GhiChu ?? DBNull.Value;
        }
    }
}
