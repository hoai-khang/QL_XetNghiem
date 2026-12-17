using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using QL_XetNghiem.Models;

namespace QL_XetNghiem.DAL
{
    internal static class PhieuXetNghiemDAL
    {
        internal const string ChoLayMau = "Chờ lấy mẫu";
        internal const int MaxQuantity = 1000;
        internal const decimal MaxAmount = 9999999999999999.99m;
        private const string Editable = @"FROM dbo.PhieuXetNghiem p WITH (UPDLOCK,HOLDLOCK)
            WHERE p.MaPhieu=@p AND p.TrangThai=N'Chờ lấy mẫu'
            AND NOT EXISTS (SELECT 1 FROM dbo.MauXetNghiem WHERE MaPhieu=p.MaPhieu)
            AND NOT EXISTS (SELECT 1 FROM dbo.KetQuaXetNghiem WHERE MaPhieu=p.MaPhieu)
            AND NOT EXISTS (SELECT 1 FROM dbo.HoaDon WHERE MaPhieu=p.MaPhieu)";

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
                cmd.Parameters.AddRange(parameters);
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        internal static DataTable Patients()
        {
            return Read("SELECT MaBN, MaBN+' - '+HoTen AS HienThi FROM dbo.BenhNhan ORDER BY MaBN");
        }

        internal static DataTable ActiveTests()
        {
            return Read(@"SELECT MaXN,TenXN,NhomXN,LoaiMau,DonGia FROM dbo.LoaiXetNghiem
                          WHERE TrangThai=1 ORDER BY TenXN");
        }

        internal static DataTable Search(string keyword)
        {
            string literal = keyword.Trim().Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
            return Read(@"SELECT p.MaPhieu,p.MaBN,b.HoTen,p.NgayLap,p.MaNVLap,n.HoTen AS NguoiLap,p.TrangThai,p.GhiChu,
                CAST(CASE WHEN p.TrangThai=N'Chờ lấy mẫu'
                    AND NOT EXISTS (SELECT 1 FROM dbo.MauXetNghiem WHERE MaPhieu=p.MaPhieu)
                    AND NOT EXISTS (SELECT 1 FROM dbo.KetQuaXetNghiem WHERE MaPhieu=p.MaPhieu)
                    AND NOT EXISTS (SELECT 1 FROM dbo.HoaDon WHERE MaPhieu=p.MaPhieu)
                    THEN 1 ELSE 0 END AS bit) AS CoTheSua
                FROM dbo.PhieuXetNghiem p JOIN dbo.BenhNhan b ON p.MaBN=b.MaBN JOIN dbo.NhanVien n ON n.MaNV=p.MaNVLap
                WHERE p.MaPhieu LIKE @k OR p.MaBN LIKE @k OR b.HoTen LIKE @k OR b.SDT LIKE @k OR p.TrangThai LIKE @k
                ORDER BY p.NgayLap DESC,p.MaPhieu DESC", new SqlParameter("@k",SqlDbType.NVarChar,-1){Value="%"+literal+"%"});
        }

        internal static DataTable Details(string ma)
        {
            return Read(@"SELECT d.MaXN,x.TenXN,x.NhomXN,x.LoaiMau,d.SoLuong,d.DonGia,d.ThanhTien
                FROM dbo.ChiTietPhieuXetNghiem d JOIN dbo.LoaiXetNghiem x ON d.MaXN=x.MaXN
                WHERE d.MaPhieu=@p ORDER BY d.MaXN", Code("@p",ma));
        }

        private static void CheckEditable(SqlConnection cn, SqlTransaction tx, string ma, bool deleting)
        {
            using (var cmd = new SqlCommand("SELECT COUNT(*) "+Editable,cn,tx))
            {
                cmd.Parameters.Add(Code("@p",ma));
                if ((int)cmd.ExecuteScalar()!=1)
                    throw new InvalidOperationException(deleting ? "Không thể xóa phiếu vì đã phát sinh dữ liệu liên quan."
                        : "Không thể sửa phiếu vì quy trình xét nghiệm đã bắt đầu.");
            }
        }

        internal static string Save(PhieuXetNghiem slip, IList<ChiTietPhieuXetNghiem> lines, DataTable original, PhieuXetNghiem before)
        {
            if (string.IsNullOrEmpty(slip.MaBN)) throw new InvalidOperationException("Vui lòng chọn bệnh nhân.");
            if (lines.Count==0) throw new InvalidOperationException("Phiếu xét nghiệm phải có ít nhất một xét nghiệm.");
            ValidateAmounts(lines);
            string normalizedNote = string.IsNullOrWhiteSpace(slip.GhiChu) ? null : slip.GhiChu.Trim();
            string ma = slip.MaPhieu;
            if (ma == null && (UserSession.Current == null || string.IsNullOrEmpty(UserSession.Current.MaNV)))
                throw new InvalidOperationException("Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại.");
            using (var cn = Database.OpenConnection())
            using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
            using (var cmd = cn.CreateCommand())
            {
                cmd.Transaction = tx;
                if (ma == null)
                {
                    cmd.CommandText = @"SELECT ISNULL(MAX(TRY_CONVERT(bigint,SUBSTRING(MaPhieu,2,11))),0)+1
                        FROM dbo.PhieuXetNghiem WITH (TABLOCKX,HOLDLOCK) WHERE MaPhieu LIKE 'P[0-9]%'
                        AND SUBSTRING(MaPhieu,2,11) NOT LIKE '%[^0-9]%'";
                    ma = "P"+((long)cmd.ExecuteScalar()).ToString("D2",CultureInfo.InvariantCulture);
                    if (ma.Length>12) throw new InvalidOperationException("Đã hết mã phiếu.");
                    cmd.CommandText = "INSERT dbo.PhieuXetNghiem(MaPhieu,MaBN,MaNVLap,GhiChu) VALUES(@p,@bn,@nv,@note)";
                    cmd.Parameters.Add(Code("@nv",UserSession.Current.MaNV));
                }
                else
                {
                    CheckEditable(cn,tx,ma,false);
                    cmd.CommandText = @"UPDATE dbo.PhieuXetNghiem SET MaBN=@bn,GhiChu=@note WHERE MaPhieu=@p
                        AND MaBN=@oldBN AND ISNULL(GhiChu,N'')=ISNULL(@oldNote,N'') AND NgayLap=@date";
                    cmd.Parameters.Add(Code("@oldBN",before.MaBN));
                    cmd.Parameters.Add("@oldNote",SqlDbType.NVarChar,250).Value=(object)before.GhiChu??DBNull.Value;
                    cmd.Parameters.Add("@date",SqlDbType.DateTime).Value=before.NgayLap;
                }
                cmd.Parameters.Add(Code("@p",ma));
                cmd.Parameters.Add(Code("@bn",slip.MaBN));
                cmd.Parameters.Add("@note",SqlDbType.NVarChar,250).Value=(object)normalizedNote??DBNull.Value;
                const string changed = "Phiếu đã thay đổi. Hãy hủy thao tác và tải lại.";
                if (cmd.ExecuteNonQuery()!=1) throw new InvalidOperationException(changed);
                if (original != null)
                {
                    cmd.CommandText = "SELECT COUNT(*) FROM dbo.ChiTietPhieuXetNghiem WHERE MaPhieu=@p";
                    if ((int)cmd.ExecuteScalar()!=original.Rows.Count) throw new InvalidOperationException(changed);
                    foreach (DataRow old in original.Rows)
                    {
                        var line = lines.FirstOrDefault(x=>x.MaPhieu==ma && x.MaXN==(string)old["MaXN"]);
                        cmd.Parameters.Clear();
                        cmd.Parameters.Add(Code("@p",ma));
                        cmd.Parameters.Add(Code("@x",(string)old["MaXN"]));
                        cmd.Parameters.Add("@old",SqlDbType.Int).Value=old["SoLuong"];
                        cmd.Parameters.Add("@price",SqlDbType.Decimal).Value=old["DonGia"];
                        cmd.CommandText = line==null ? "DELETE FROM dbo.ChiTietPhieuXetNghiem" :
                            "UPDATE dbo.ChiTietPhieuXetNghiem SET SoLuong=@qty";
                        if (line!=null) cmd.Parameters.Add("@qty",SqlDbType.Int).Value=line.SoLuong;
                        cmd.CommandText += " WHERE MaPhieu=@p AND MaXN=@x AND SoLuong=@old AND DonGia=@price";
                        if (cmd.ExecuteNonQuery()!=1) throw new InvalidOperationException(changed);
                    }
                }
                foreach (var line in lines)
                {
                    if (line.MaPhieu==ma && original!=null && original.Rows.Cast<DataRow>().Any(r=>(string)r["MaXN"]==line.MaXN)) continue;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add(Code("@p",ma));
                    cmd.Parameters.Add(Code("@x",line.MaXN));
                    cmd.Parameters.Add("@qty",SqlDbType.Int).Value=line.SoLuong;
                    cmd.Parameters.Add("@price",SqlDbType.Decimal).Value=line.DonGia;
                    cmd.CommandText = @"INSERT dbo.ChiTietPhieuXetNghiem(MaPhieu,MaXN,SoLuong,DonGia)
                        SELECT @p,MaXN,@qty,DonGia FROM dbo.LoaiXetNghiem WHERE MaXN=@x AND TrangThai=1 AND DonGia=@price";
                    if (cmd.ExecuteNonQuery()!=1)
                        throw new InvalidOperationException("Xét nghiệm hoặc giá đã thay đổi. Hãy tải lại danh mục.");
                }
                tx.Commit();
                return ma;
            }
        }

        private static void ValidateAmounts(IList<ChiTietPhieuXetNghiem> lines)
        {
            decimal total = 0m;
            foreach (var line in lines)
            {
                if (line.SoLuong <= 0 || line.SoLuong > MaxQuantity)
                    throw new InvalidOperationException("Số lượng xét nghiệm phải từ 1 đến " + MaxQuantity + ".");
                if (line.DonGia < 0 || line.DonGia > MaxAmount)
                    throw new OverflowException("Đơn giá vượt quá giới hạn cho phép.");
                decimal lineTotal = checked(line.SoLuong * line.DonGia);
                if (lineTotal > MaxAmount)
                    throw new OverflowException("Thành tiền vượt quá giới hạn cho phép.");
                total = checked(total + lineTotal);
                if (total > MaxAmount)
                    throw new OverflowException("Tổng tiền vượt quá giới hạn cho phép.");
            }
        }

        internal static void Delete(string ma)
        {
            using (var cn=Database.OpenConnection())
            using (var tx=cn.BeginTransaction(IsolationLevel.Serializable))
            using (var cmd=new SqlCommand(@"DELETE dbo.ChiTietPhieuXetNghiem WHERE MaPhieu=@p;
                DELETE dbo.PhieuXetNghiem WHERE MaPhieu=@p",cn,tx))
            {
                CheckEditable(cn,tx,ma,true);
                cmd.Parameters.Add(Code("@p",ma));
                cmd.ExecuteNonQuery();
                tx.Commit();
            }
        }
    }
}
