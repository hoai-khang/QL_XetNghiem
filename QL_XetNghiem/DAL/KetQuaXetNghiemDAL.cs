using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using QL_XetNghiem.Models;

namespace QL_XetNghiem.DAL
{
    internal static class KetQuaXetNghiemDAL
    {
        private const string DaTraKetQua = "Đã trả kết quả";
        private const string HoanThanh = "Hoàn thành";
        private const string DangXetNghiem = "Đang xét nghiệm";
        private const string DaLayMau = "Đã lấy mẫu";

        private const string MauDaLay = "Đã lấy";
        private const string MauDangXuLy = "Đang xử lý";
        private const string MauDaXuLy = "Đã xử lý";
        private const string MauKhongDat = "Không đạt";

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
                throw new InvalidOperationException("Bạn không có quyền thực hiện thao tác trên kết quả xét nghiệm.");
        }

        private static string NormalizeOptional(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        internal static DataTable Search(string keyword)
        {
            string literal = (keyword ?? string.Empty).Trim()
                .Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
            return Read(@"SELECT k.MaKQ, k.MaPhieu, p.MaBN, b.HoTen AS TenBenhNhan,
                    k.MaXN, x.TenXN, k.MaMau, m.LoaiMau,
                    k.KetQua, k.DonVi, k.GiaTriThamChieu,
                    k.MaNVThucHien, n.HoTen AS NhanVienThucHien,
                    k.NgayThucHien, k.GhiChu, p.TrangThai AS TrangThaiPhieu,
                    CAST(CASE WHEN p.TrangThai <> N'Đã trả kết quả' THEN 1 ELSE 0 END AS bit) AS CoTheSua
                FROM dbo.KetQuaXetNghiem k
                JOIN dbo.PhieuXetNghiem p ON k.MaPhieu = p.MaPhieu
                JOIN dbo.BenhNhan b ON p.MaBN = b.MaBN
                JOIN dbo.LoaiXetNghiem x ON k.MaXN = x.MaXN
                JOIN dbo.MauXetNghiem m ON k.MaPhieu = m.MaPhieu AND k.MaMau = m.MaMau
                JOIN dbo.NhanVien n ON k.MaNVThucHien = n.MaNV
                WHERE k.MaKQ LIKE @k OR k.MaPhieu LIKE @k OR p.MaBN LIKE @k
                    OR b.HoTen LIKE @k OR k.MaXN LIKE @k OR x.TenXN LIKE @k
                    OR k.MaMau LIKE @k OR k.KetQua LIKE @k
                ORDER BY k.NgayThucHien DESC, k.MaKQ DESC",
                new SqlParameter("@k", SqlDbType.NVarChar, -1) { Value = "%" + literal + "%" });
        }

        internal static DataTable EligibleSamples()
        {
            return Read(@"SELECT m.MaMau, m.MaPhieu, m.LoaiMau, m.ThoiGianLayMau, m.TrangThai AS TrangThaiMau,
                    p.MaBN, b.HoTen AS TenBenhNhan, p.TrangThai AS TrangThaiPhieu,
                    m.MaMau + N' - ' + m.MaPhieu + N' - ' + b.HoTen + N' (' + m.LoaiMau + N')' AS HienThi
                FROM dbo.MauXetNghiem m
                JOIN dbo.PhieuXetNghiem p ON m.MaPhieu = p.MaPhieu
                JOIN dbo.BenhNhan b ON p.MaBN = b.MaBN
                WHERE p.TrangThai <> N'Đã trả kết quả'
                  AND m.TrangThai <> N'Không đạt'
                  AND EXISTS (
                      SELECT 1
                      FROM dbo.ChiTietPhieuXetNghiem d
                      JOIN dbo.LoaiXetNghiem x ON d.MaXN = x.MaXN
                      WHERE d.MaPhieu = m.MaPhieu
                        AND x.LoaiMau = m.LoaiMau
                        AND NOT EXISTS (
                            SELECT 1 FROM dbo.KetQuaXetNghiem k
                            WHERE k.MaPhieu = d.MaPhieu AND k.MaXN = d.MaXN
                        )
                  )
                ORDER BY m.ThoiGianLayMau DESC, m.MaMau DESC");
        }

        internal static DataTable PendingTestsForSample(string maPhieu, string loaiMau)
        {
            if (string.IsNullOrEmpty(maPhieu) || string.IsNullOrEmpty(loaiMau))
                return new DataTable();
            return Read(@"SELECT d.MaXN, x.TenXN, x.NhomXN, x.LoaiMau, x.DonViTinh, x.GiaTriThamChieu,
                    d.MaXN + N' - ' + x.TenXN AS HienThi
                FROM dbo.ChiTietPhieuXetNghiem d
                JOIN dbo.LoaiXetNghiem x ON d.MaXN = x.MaXN
                WHERE d.MaPhieu = @p
                  AND x.LoaiMau = @lm
                  AND NOT EXISTS (
                      SELECT 1 FROM dbo.KetQuaXetNghiem k
                      WHERE k.MaPhieu = d.MaPhieu AND k.MaXN = d.MaXN
                  )
                ORDER BY d.MaXN",
                Code("@p", maPhieu),
                new SqlParameter("@lm", SqlDbType.NVarChar, 60) { Value = loaiMau });
        }

        internal static DataTable ActiveEmployees()
        {
            return Read(@"SELECT MaNV, MaNV + N' - ' + HoTen AS HienThi
                FROM dbo.NhanVien
                WHERE TrangThai = 1
                ORDER BY MaNV");
        }

        internal static string Create(KetQuaXetNghiem result)
        {
            EnsureAuthorized();
            if (result == null || string.IsNullOrEmpty(result.MaPhieu) || string.IsNullOrEmpty(result.MaMau))
                throw new InvalidOperationException("Vui lòng chọn mẫu xét nghiệm.");
            if (string.IsNullOrEmpty(result.MaXN))
                throw new InvalidOperationException("Vui lòng chọn xét nghiệm cần nhập kết quả.");
            if (string.IsNullOrEmpty(result.MaNVThucHien))
                throw new InvalidOperationException("Vui lòng chọn nhân viên thực hiện.");
            if (string.IsNullOrWhiteSpace(result.KetQua))
                throw new InvalidOperationException("Vui lòng nhập kết quả xét nghiệm.");
            string ketQua = result.KetQua.Trim();
            if (ketQua.Length > 150)
                throw new InvalidOperationException("Kết quả xét nghiệm không được vượt quá 150 ký tự.");
            string ghiChu = NormalizeOptional(result.GhiChu);

            using (var cn = Database.OpenConnection())
            using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
            using (var cmd = cn.CreateCommand())
            {
                cmd.Transaction = tx;

                // 1. Kiểm tra phiếu & mẫu hợp lệ.
                cmd.CommandText = @"SELECT p.TrangThai, m.LoaiMau, m.ThoiGianLayMau, m.TrangThai
                    FROM dbo.PhieuXetNghiem p WITH (UPDLOCK, HOLDLOCK)
                    JOIN dbo.MauXetNghiem m WITH (UPDLOCK, HOLDLOCK) ON p.MaPhieu = m.MaPhieu
                    WHERE p.MaPhieu = @p AND m.MaMau = @m";
                cmd.Parameters.Add(Code("@p", result.MaPhieu));
                cmd.Parameters.Add(Code("@m", result.MaMau));
                string slipStatus, loaiMau, sampleStatus;
                DateTime sampleTime;
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        throw new InvalidOperationException("Không tìm thấy mẫu xét nghiệm tương ứng với phiếu.");
                    slipStatus = reader.GetString(0);
                    loaiMau = reader.GetString(1);
                    sampleTime = reader.GetDateTime(2);
                    sampleStatus = reader.GetString(3);
                }

                if (slipStatus == DaTraKetQua)
                    throw new InvalidOperationException("Không thể thêm kết quả vì phiếu đã trả kết quả.");
                if (sampleStatus == MauKhongDat)
                    throw new InvalidOperationException("Không thể nhập kết quả từ mẫu có trạng thái Không đạt.");
                if (result.NgayThucHien < sampleTime)
                    throw new InvalidOperationException("Ngày thực hiện không được trước thời gian lấy mẫu (" + sampleTime.ToString("dd/MM/yyyy HH:mm") + ").");
                if (result.NgayThucHien > DateTime.Now.AddMinutes(5))
                    throw new InvalidOperationException("Ngày thực hiện không được lớn hơn thời điểm hiện tại.");

                // 2. Kiểm tra (MaPhieu, MaXN) tồn tại và khớp LoaiMau; đồng thời lấy snapshot DonViTinh & GiaTriThamChieu.
                cmd.Parameters.Clear();
                cmd.CommandText = @"SELECT x.LoaiMau, x.DonViTinh, x.GiaTriThamChieu
                    FROM dbo.ChiTietPhieuXetNghiem d
                    JOIN dbo.LoaiXetNghiem x ON d.MaXN = x.MaXN
                    WHERE d.MaPhieu = @p AND d.MaXN = @x";
                cmd.Parameters.Add(Code("@p", result.MaPhieu));
                cmd.Parameters.Add(Code("@x", result.MaXN));
                string testSampleType, snapDonVi, snapThamChieu;
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        throw new InvalidOperationException("Xét nghiệm không tồn tại trong phiếu.");
                    testSampleType = reader.GetString(0);
                    snapDonVi = reader.IsDBNull(1) ? null : reader.GetString(1);
                    snapThamChieu = reader.IsDBNull(2) ? null : reader.GetString(2);
                }

                if (!string.Equals(testSampleType, loaiMau, StringComparison.Ordinal))
                    throw new InvalidOperationException("Loại mẫu của xét nghiệm (" + testSampleType + ") không khớp với mẫu đã chọn (" + loaiMau + ").");

                // 3. Chống trùng kết quả (MaPhieu, MaXN).
                cmd.Parameters.Clear();
                cmd.CommandText = @"SELECT COUNT(*) FROM dbo.KetQuaXetNghiem WITH (UPDLOCK, HOLDLOCK)
                    WHERE MaPhieu = @p AND MaXN = @x";
                cmd.Parameters.Add(Code("@p", result.MaPhieu));
                cmd.Parameters.Add(Code("@x", result.MaXN));
                if ((int)cmd.ExecuteScalar() > 0)
                    throw new InvalidOperationException("Xét nghiệm này đã có kết quả trong phiếu.");

                // 4. Kiểm tra nhân viên thực hiện đang hoạt động.
                cmd.Parameters.Clear();
                cmd.CommandText = "SELECT COUNT(*) FROM dbo.NhanVien WHERE MaNV = @nv AND TrangThai = 1";
                cmd.Parameters.Add(Code("@nv", result.MaNVThucHien));
                if ((int)cmd.ExecuteScalar() != 1)
                    throw new InvalidOperationException("Nhân viên thực hiện không tồn tại hoặc đã ngừng hoạt động.");

                // 5. Sinh mã tự động dạng K01, K02, ...
                cmd.Parameters.Clear();
                cmd.CommandText = @"SELECT ISNULL(MAX(TRY_CONVERT(bigint, SUBSTRING(MaKQ, 2, 11))), 0) + 1
                    FROM dbo.KetQuaXetNghiem WITH (TABLOCKX, HOLDLOCK)
                    WHERE MaKQ LIKE 'K[0-9]%' AND SUBSTRING(MaKQ, 2, 11) NOT LIKE '%[^0-9]%'";
                string maKQ = "K" + ((long)cmd.ExecuteScalar()).ToString("D2", CultureInfo.InvariantCulture);
                if (maKQ.Length > 12)
                    throw new InvalidOperationException("Đã hết mã kết quả xét nghiệm.");

                // 6. Lưu kết quả (DonVi và GiaTriThamChieu là snapshot tại thời điểm tạo).
                string donVi = result.DonVi == null ? snapDonVi : NormalizeOptional(result.DonVi);
                string thamChieu = result.GiaTriThamChieu == null ? snapThamChieu : NormalizeOptional(result.GiaTriThamChieu);

                cmd.CommandText = @"INSERT dbo.KetQuaXetNghiem
                    (MaKQ, MaPhieu, MaXN, MaMau, KetQua, DonVi, GiaTriThamChieu, MaNVThucHien, NgayThucHien, GhiChu)
                    VALUES (@kq, @p, @x, @m, @val, @dv, @tc, @nv, @ngay, @gc)";
                cmd.Parameters.Add(Code("@kq", maKQ));
                cmd.Parameters.Add(Code("@p", result.MaPhieu));
                cmd.Parameters.Add(Code("@x", result.MaXN));
                cmd.Parameters.Add(Code("@m", result.MaMau));
                cmd.Parameters.Add("@val", SqlDbType.NVarChar, 150).Value = ketQua;
                cmd.Parameters.Add("@dv", SqlDbType.NVarChar, 30).Value = (object)donVi ?? DBNull.Value;
                cmd.Parameters.Add("@tc", SqlDbType.NVarChar, 100).Value = (object)thamChieu ?? DBNull.Value;
                cmd.Parameters.Add(Code("@nv", result.MaNVThucHien));
                cmd.Parameters.Add("@ngay", SqlDbType.DateTime).Value = result.NgayThucHien;
                cmd.Parameters.Add("@gc", SqlDbType.NVarChar, 250).Value = (object)ghiChu ?? DBNull.Value;
                cmd.ExecuteNonQuery();

                // 7. Đồng bộ trạng thái mẫu và phiếu.
                SyncStates(cn, tx, result.MaPhieu, result.MaMau, loaiMau, false);

                tx.Commit();
                return maKQ;
            }
        }

        internal static void Update(KetQuaXetNghiem result, KetQuaXetNghiem before)
        {
            EnsureAuthorized();
            if (result == null || before == null || string.IsNullOrEmpty(result.MaKQ))
                throw new InvalidOperationException("Vui lòng chọn kết quả xét nghiệm cần sửa.");
            if (string.IsNullOrWhiteSpace(result.KetQua))
                throw new InvalidOperationException("Vui lòng nhập kết quả xét nghiệm.");
            string ketQua = result.KetQua.Trim();
            if (ketQua.Length > 150)
                throw new InvalidOperationException("Kết quả xét nghiệm không được vượt quá 150 ký tự.");
            if (string.IsNullOrEmpty(result.MaNVThucHien))
                throw new InvalidOperationException("Vui lòng chọn nhân viên thực hiện.");

            string donVi = NormalizeOptional(result.DonVi);
            string thamChieu = NormalizeOptional(result.GiaTriThamChieu);
            string ghiChu = NormalizeOptional(result.GhiChu);

            using (var cn = Database.OpenConnection())
            using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
            using (var cmd = cn.CreateCommand())
            {
                cmd.Transaction = tx;

                // 1. Kiểm tra phiếu chưa 'Đã trả kết quả' và ngày thực hiện >= thời gian lấy mẫu.
                cmd.CommandText = @"SELECT p.TrangThai, m.ThoiGianLayMau
                    FROM dbo.KetQuaXetNghiem k WITH (UPDLOCK, HOLDLOCK)
                    JOIN dbo.PhieuXetNghiem p WITH (UPDLOCK, HOLDLOCK) ON k.MaPhieu = p.MaPhieu
                    JOIN dbo.MauXetNghiem m ON k.MaPhieu = m.MaPhieu AND k.MaMau = m.MaMau
                    WHERE k.MaKQ = @kq";
                cmd.Parameters.Add(Code("@kq", result.MaKQ));
                string slipStatus;
                DateTime sampleTime;
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        throw new InvalidOperationException("Kết quả xét nghiệm không tồn tại hoặc đã bị xóa.");
                    slipStatus = reader.GetString(0);
                    sampleTime = reader.GetDateTime(1);
                }

                if (slipStatus == DaTraKetQua)
                    throw new InvalidOperationException("Không thể sửa kết quả vì phiếu đã trả kết quả.");
                if (result.NgayThucHien < sampleTime)
                    throw new InvalidOperationException("Ngày thực hiện không được trước thời gian lấy mẫu (" + sampleTime.ToString("dd/MM/yyyy HH:mm") + ").");
                if (result.NgayThucHien > DateTime.Now.AddMinutes(5))
                    throw new InvalidOperationException("Ngày thực hiện không được lớn hơn thời điểm hiện tại.");

                if (result.MaNVThucHien != before.MaNVThucHien)
                {
                    cmd.Parameters.Clear();
                    cmd.CommandText = "SELECT COUNT(*) FROM dbo.NhanVien WHERE MaNV = @nv AND TrangThai = 1";
                    cmd.Parameters.Add(Code("@nv", result.MaNVThucHien));
                    if ((int)cmd.ExecuteScalar() != 1)
                        throw new InvalidOperationException("Nhân viên thực hiện không tồn tại hoặc đã ngừng hoạt động.");
                }

                // 2. Cập nhật với kiểm tra đồng thời (optimistic concurrency).
                cmd.Parameters.Clear();
                cmd.CommandText = @"UPDATE dbo.KetQuaXetNghiem
                    SET KetQua = @val, DonVi = @dv, GiaTriThamChieu = @tc,
                        MaNVThucHien = @nv, NgayThucHien = @ngay, GhiChu = @gc
                    WHERE MaKQ = @kq
                      AND KetQua = @oldVal
                      AND ISNULL(DonVi, N'') = ISNULL(@oldDv, N'')
                      AND ISNULL(GiaTriThamChieu, N'') = ISNULL(@oldTc, N'')
                      AND MaNVThucHien = @oldNv
                      AND NgayThucHien = @oldNgay
                      AND ISNULL(GhiChu, N'') = ISNULL(@oldGc, N'')";
                cmd.Parameters.Add(Code("@kq", result.MaKQ));
                cmd.Parameters.Add("@val", SqlDbType.NVarChar, 150).Value = ketQua;
                cmd.Parameters.Add("@dv", SqlDbType.NVarChar, 30).Value = (object)donVi ?? DBNull.Value;
                cmd.Parameters.Add("@tc", SqlDbType.NVarChar, 100).Value = (object)thamChieu ?? DBNull.Value;
                cmd.Parameters.Add(Code("@nv", result.MaNVThucHien));
                cmd.Parameters.Add("@ngay", SqlDbType.DateTime).Value = result.NgayThucHien;
                cmd.Parameters.Add("@gc", SqlDbType.NVarChar, 250).Value = (object)ghiChu ?? DBNull.Value;

                cmd.Parameters.Add("@oldVal", SqlDbType.NVarChar, 150).Value = before.KetQua;
                cmd.Parameters.Add("@oldDv", SqlDbType.NVarChar, 30).Value = (object)NormalizeOptional(before.DonVi) ?? DBNull.Value;
                cmd.Parameters.Add("@oldTc", SqlDbType.NVarChar, 100).Value = (object)NormalizeOptional(before.GiaTriThamChieu) ?? DBNull.Value;
                cmd.Parameters.Add(Code("@oldNv", before.MaNVThucHien));
                cmd.Parameters.Add("@oldNgay", SqlDbType.DateTime).Value = before.NgayThucHien;
                cmd.Parameters.Add("@oldGc", SqlDbType.NVarChar, 250).Value = (object)NormalizeOptional(before.GhiChu) ?? DBNull.Value;

                if (cmd.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("Dữ liệu kết quả đã thay đổi. Vui lòng hủy thao tác và tải lại.");

                tx.Commit();
            }
        }

        internal static void Delete(string maKQ)
        {
            EnsureAuthorized();
            if (string.IsNullOrEmpty(maKQ))
                throw new InvalidOperationException("Vui lòng chọn kết quả xét nghiệm cần xóa.");

            using (var cn = Database.OpenConnection())
            using (var tx = cn.BeginTransaction(IsolationLevel.Serializable))
            using (var cmd = cn.CreateCommand())
            {
                cmd.Transaction = tx;

                // 1. Khóa và kiểm tra trạng thái phiếu.
                cmd.CommandText = @"SELECT k.MaPhieu, k.MaMau, m.LoaiMau, p.TrangThai
                    FROM dbo.KetQuaXetNghiem k WITH (UPDLOCK, HOLDLOCK)
                    JOIN dbo.PhieuXetNghiem p WITH (UPDLOCK, HOLDLOCK) ON k.MaPhieu = p.MaPhieu
                    JOIN dbo.MauXetNghiem m WITH (UPDLOCK, HOLDLOCK) ON k.MaPhieu = m.MaPhieu AND k.MaMau = m.MaMau
                    WHERE k.MaKQ = @kq";
                cmd.Parameters.Add(Code("@kq", maKQ));
                string maPhieu, maMau, loaiMau, slipStatus;
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        throw new InvalidOperationException("Kết quả xét nghiệm không tồn tại hoặc đã bị xóa.");
                    maPhieu = reader.GetString(0);
                    maMau = reader.GetString(1);
                    loaiMau = reader.GetString(2);
                    slipStatus = reader.GetString(3);
                }

                if (slipStatus == DaTraKetQua)
                    throw new InvalidOperationException("Không thể xóa kết quả vì phiếu đã trả kết quả.");

                // 2. Xóa kết quả.
                cmd.Parameters.Clear();
                cmd.CommandText = "DELETE FROM dbo.KetQuaXetNghiem WHERE MaKQ = @kq";
                cmd.Parameters.Add(Code("@kq", maKQ));
                if (cmd.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("Kết quả xét nghiệm đã bị xóa.");

                // 3. Đồng bộ lại trạng thái mẫu và phiếu dựa trên toàn bộ kết quả còn lại.
                SyncStates(cn, tx, maPhieu, maMau, loaiMau, true);

                tx.Commit();
            }
        }

        private static void SyncStates(SqlConnection cn, SqlTransaction tx, string maPhieu, string maMau, string loaiMau, bool isDelete)
        {
            using (var cmd = cn.CreateCommand())
            {
                cmd.Transaction = tx;

                // --- Đồng bộ MauXetNghiem ---
                cmd.CommandText = "SELECT TrangThai FROM dbo.MauXetNghiem WITH (UPDLOCK, HOLDLOCK) WHERE MaPhieu = @p AND MaMau = @m";
                cmd.Parameters.Add(Code("@p", maPhieu));
                cmd.Parameters.Add(Code("@m", maMau));
                string currentSampleStatus = cmd.ExecuteScalar() as string;

                if (currentSampleStatus != null && currentSampleStatus != MauKhongDat)
                {
                    cmd.Parameters.Clear();
                    cmd.CommandText = @"SELECT COUNT(*)
                        FROM dbo.ChiTietPhieuXetNghiem d
                        JOIN dbo.LoaiXetNghiem x ON d.MaXN = x.MaXN
                        WHERE d.MaPhieu = @p AND x.LoaiMau = @lm";
                    cmd.Parameters.Add(Code("@p", maPhieu));
                    cmd.Parameters.Add("@lm", SqlDbType.NVarChar, 60).Value = loaiMau;
                    int totalForSample = (int)cmd.ExecuteScalar();

                    cmd.Parameters.Clear();
                    cmd.CommandText = "SELECT COUNT(*) FROM dbo.KetQuaXetNghiem WHERE MaPhieu = @p AND MaMau = @m";
                    cmd.Parameters.Add(Code("@p", maPhieu));
                    cmd.Parameters.Add(Code("@m", maMau));
                    int doneForSample = (int)cmd.ExecuteScalar();

                    string nextSampleStatus = currentSampleStatus;
                    if (totalForSample > 0 && doneForSample >= totalForSample)
                        nextSampleStatus = MauDaXuLy;
                    else if (doneForSample > 0)
                        nextSampleStatus = MauDangXuLy;
                    else if (isDelete)
                        nextSampleStatus = MauDaLay;

                    if (nextSampleStatus != currentSampleStatus)
                    {
                        cmd.Parameters.Clear();
                        cmd.CommandText = "UPDATE dbo.MauXetNghiem SET TrangThai = @tt WHERE MaPhieu = @p AND MaMau = @m AND TrangThai <> N'Không đạt'";
                        cmd.Parameters.Add("@tt", SqlDbType.NVarChar, 30).Value = nextSampleStatus;
                        cmd.Parameters.Add(Code("@p", maPhieu));
                        cmd.Parameters.Add(Code("@m", maMau));
                        cmd.ExecuteNonQuery();
                    }
                }

                // --- Đồng bộ PhieuXetNghiem (tuyệt đối không ghi đè 'Đã trả kết quả') ---
                cmd.Parameters.Clear();
                cmd.CommandText = "SELECT TrangThai FROM dbo.PhieuXetNghiem WITH (UPDLOCK, HOLDLOCK) WHERE MaPhieu = @p";
                cmd.Parameters.Add(Code("@p", maPhieu));
                string currentSlipStatus = cmd.ExecuteScalar() as string;

                if (currentSlipStatus != null && currentSlipStatus != DaTraKetQua)
                {
                    cmd.Parameters.Clear();
                    cmd.CommandText = "SELECT COUNT(*) FROM dbo.ChiTietPhieuXetNghiem WHERE MaPhieu = @p";
                    cmd.Parameters.Add(Code("@p", maPhieu));
                    int totalForSlip = (int)cmd.ExecuteScalar();

                    cmd.Parameters.Clear();
                    cmd.CommandText = "SELECT COUNT(*) FROM dbo.KetQuaXetNghiem WHERE MaPhieu = @p";
                    cmd.Parameters.Add(Code("@p", maPhieu));
                    int doneForSlip = (int)cmd.ExecuteScalar();

                    string nextSlipStatus = currentSlipStatus;
                    if (totalForSlip > 0 && doneForSlip >= totalForSlip)
                        nextSlipStatus = HoanThanh;
                    else if (doneForSlip > 0)
                        nextSlipStatus = DangXetNghiem;
                    else if (isDelete && (currentSlipStatus == DangXetNghiem || currentSlipStatus == HoanThanh))
                        nextSlipStatus = DaLayMau;

                    if (nextSlipStatus != currentSlipStatus)
                    {
                        cmd.Parameters.Clear();
                        cmd.CommandText = "UPDATE dbo.PhieuXetNghiem SET TrangThai = @tt WHERE MaPhieu = @p AND TrangThai <> N'Đã trả kết quả'";
                        cmd.Parameters.Add("@tt", SqlDbType.NVarChar, 30).Value = nextSlipStatus;
                        cmd.Parameters.Add(Code("@p", maPhieu));
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}
