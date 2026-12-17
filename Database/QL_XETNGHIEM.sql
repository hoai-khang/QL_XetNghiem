-- Chạy toàn bộ script bằng SSMS hoặc sqlcmd (UTF-8).
-- Cài lần đầu. Nếu đã có bảng trùng tên, giao dịch sẽ dừng và hoàn tác.
USE master;
GO
IF DB_ID(N'QL_XETNGHIEM') IS NULL
    EXEC(N'CREATE DATABASE QL_XETNGHIEM');
GO
USE QL_XETNGHIEM;
GO
SET XACT_ABORT ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
BEGIN TRY
    BEGIN TRANSACTION;

CREATE TABLE dbo.NhanVien (
    MaNV varchar(12) PRIMARY KEY,
    HoTen nvarchar(100) NOT NULL,
    NgaySinh date NULL,
    GioiTinh nvarchar(15) NULL,
    SDT varchar(20) NULL,
    ChucVu nvarchar(60) NOT NULL,
    TrangThai bit NOT NULL DEFAULT 1
);

CREATE TABLE dbo.TaiKhoan (
    MaTK varchar(12) PRIMARY KEY,
    TenDangNhap nvarchar(50) NOT NULL UNIQUE,
    MatKhau nvarchar(128) NOT NULL,
    MaNV varchar(12) NOT NULL UNIQUE REFERENCES dbo.NhanVien(MaNV),
    VaiTro varchar(12) NOT NULL CHECK (VaiTro IN ('Admin','TiepNhan','XetNghiem')),
    TrangThai bit NOT NULL DEFAULT 1
);

CREATE TABLE dbo.BenhNhan (
    MaBN varchar(12) PRIMARY KEY,
    HoTen nvarchar(100) NOT NULL,
    NgaySinh date NULL,
    GioiTinh nvarchar(15) NULL,
    SDT varchar(20) NULL,
    DiaChi nvarchar(200) NULL,
    CCCD varchar(12) NULL CHECK (LEN(CCCD) = 12 AND CCCD NOT LIKE '%[^0-9]%'),
    GhiChu nvarchar(250) NULL
);
CREATE UNIQUE INDEX UX_BenhNhan_CCCD ON dbo.BenhNhan(CCCD) WHERE CCCD IS NOT NULL;

CREATE TABLE dbo.LoaiXetNghiem (
    MaXN varchar(12) PRIMARY KEY,
    TenXN nvarchar(120) NOT NULL UNIQUE,
    NhomXN nvarchar(60) NOT NULL,
    LoaiMau nvarchar(60) NOT NULL,
    DonViTinh nvarchar(30) NULL,
    GiaTriThamChieu nvarchar(100) NULL,
    DonGia decimal(18,2) NOT NULL CHECK (DonGia >= 0),
    ThoiGianDuKien int NULL CHECK (ThoiGianDuKien > 0), -- phút
    TrangThai bit NOT NULL DEFAULT 1
);

CREATE TABLE dbo.PhieuXetNghiem (
    MaPhieu varchar(12) PRIMARY KEY,
    MaBN varchar(12) NOT NULL REFERENCES dbo.BenhNhan(MaBN),
    NgayLap datetime NOT NULL DEFAULT GETDATE(),
    MaNVLap varchar(12) NOT NULL REFERENCES dbo.NhanVien(MaNV),
    TrangThai nvarchar(30) NOT NULL DEFAULT N'Chờ lấy mẫu'
        CHECK (TrangThai IN (N'Chờ lấy mẫu',N'Đã lấy mẫu',N'Đang xét nghiệm',N'Hoàn thành',N'Đã trả kết quả')),
    GhiChu nvarchar(250) NULL
);

CREATE TABLE dbo.ChiTietPhieuXetNghiem (
    MaPhieu varchar(12) NOT NULL REFERENCES dbo.PhieuXetNghiem(MaPhieu),
    MaXN varchar(12) NOT NULL REFERENCES dbo.LoaiXetNghiem(MaXN),
    SoLuong int NOT NULL DEFAULT 1 CHECK (SoLuong > 0),
    DonGia decimal(18,2) NOT NULL CHECK (DonGia >= 0),
    ThanhTien AS CONVERT(decimal(18,2), SoLuong * DonGia),
    PRIMARY KEY (MaPhieu, MaXN)
);

CREATE TABLE dbo.MauXetNghiem (
    MaMau varchar(12) PRIMARY KEY,
    MaPhieu varchar(12) NOT NULL REFERENCES dbo.PhieuXetNghiem(MaPhieu),
    LoaiMau nvarchar(60) NOT NULL,
    ThoiGianLayMau datetime NOT NULL DEFAULT GETDATE(),
    MaNVLayMau varchar(12) NOT NULL REFERENCES dbo.NhanVien(MaNV),
    TrangThai nvarchar(30) NOT NULL DEFAULT N'Đã lấy'
        CHECK (TrangThai IN (N'Đã lấy',N'Đang xử lý',N'Đã xử lý',N'Không đạt')),
    GhiChu nvarchar(250) NULL,
    UNIQUE (MaPhieu, MaMau)
);

CREATE TABLE dbo.KetQuaXetNghiem (
    MaKQ varchar(12) PRIMARY KEY,
    MaPhieu varchar(12) NOT NULL,
    MaXN varchar(12) NOT NULL,
    MaMau varchar(12) NOT NULL,
    KetQua nvarchar(150) NOT NULL CHECK (LEN(LTRIM(KetQua)) > 0),
    DonVi nvarchar(30) NULL,
    GiaTriThamChieu nvarchar(100) NULL,
    MaNVThucHien varchar(12) NOT NULL REFERENCES dbo.NhanVien(MaNV),
    NgayThucHien datetime NOT NULL DEFAULT GETDATE(),
    GhiChu nvarchar(250) NULL,
    UNIQUE (MaPhieu, MaXN),
    FOREIGN KEY (MaPhieu, MaXN) REFERENCES dbo.ChiTietPhieuXetNghiem(MaPhieu, MaXN),
    FOREIGN KEY (MaPhieu, MaMau) REFERENCES dbo.MauXetNghiem(MaPhieu, MaMau)
);

CREATE TABLE dbo.HoaDon (
    MaHD varchar(12) PRIMARY KEY,
    MaPhieu varchar(12) NOT NULL UNIQUE REFERENCES dbo.PhieuXetNghiem(MaPhieu),
    NgayThanhToan datetime NULL,
    TongTien decimal(18,2) NOT NULL CHECK (TongTien >= 0),
    GiamGia decimal(18,2) NOT NULL DEFAULT 0,
    ThanhTien AS CONVERT(decimal(18,2), TongTien - GiamGia),
    PhuongThucThanhToan nvarchar(25) NULL CHECK (PhuongThucThanhToan IN (N'Tiền mặt',N'Chuyển khoản')),
    MaNVThu varchar(12) NULL REFERENCES dbo.NhanVien(MaNV),
    TrangThai nvarchar(25) NOT NULL DEFAULT N'Chờ thanh toán',
    CHECK (GiamGia >= 0 AND GiamGia <= TongTien),
    CHECK ((TrangThai = N'Chờ thanh toán' AND NgayThanhToan IS NULL AND MaNVThu IS NULL AND PhuongThucThanhToan IS NULL)
        OR (TrangThai = N'Đã thanh toán' AND NgayThanhToan IS NOT NULL AND MaNVThu IS NOT NULL AND PhuongThucThanhToan IS NOT NULL))
);

-- Toàn bộ hồ sơ, giá và kết quả dưới đây chỉ là dữ liệu giả để kiểm thử.
INSERT dbo.NhanVien (MaNV, HoTen, ChucVu) VALUES
('NV01',N'Nhân viên mẫu A',N'Quản trị'),('NV02',N'Nhân viên mẫu B',N'Tiếp nhận'),
('NV03',N'Nhân viên mẫu C',N'Kỹ thuật viên'),('NV04',N'Nhân viên mẫu D',N'Tiếp nhận'),
('NV05',N'Nhân viên mẫu E',N'Kỹ thuật viên');

-- Mật khẩu rõ chỉ dành cho demo. Ứng dụng thực tế phải lưu hàm băm mật khẩu kèm salt riêng.
INSERT dbo.TaiKhoan (MaTK, TenDangNhap, MatKhau, MaNV, VaiTro) VALUES
('TK01','admin','Demo123','NV01','Admin'),('TK02','tiepnhan','Demo123','NV02','TiepNhan'),
('TK03','xetnghiem','Demo123','NV03','XetNghiem');

INSERT dbo.BenhNhan (MaBN, HoTen, NgaySinh) VALUES
('BN01',N'Bệnh nhân mẫu A','19800101'),
('BN02',N'Bệnh nhân mẫu B','19810101'),
('BN03',N'Bệnh nhân mẫu C','19820101'),
('BN04',N'Bệnh nhân mẫu D','19830101'),
('BN05',N'Bệnh nhân mẫu E','19840101'),
('BN06',N'Bệnh nhân mẫu F','19850101'),
('BN07',N'Bệnh nhân mẫu G','19860101'),
('BN08',N'Bệnh nhân mẫu H','19870101'),
('BN09',N'Bệnh nhân mẫu I','19880101'),
('BN10',N'Bệnh nhân mẫu J','19890101');

INSERT dbo.LoaiXetNghiem (MaXN, TenXN, NhomXN, LoaiMau, DonViTinh, DonGia, ThoiGianDuKien) VALUES
('XN01',N'Glucose',N'Sinh hóa',N'Huyết thanh',N'mmol/L',30000,60),
('XN02',N'Cholesterol',N'Sinh hóa',N'Huyết thanh',N'mmol/L',35000,60),
('XN03',N'Triglycerid',N'Sinh hóa',N'Huyết thanh',N'mmol/L',40000,60),
('XN04',N'Acid uric',N'Sinh hóa',N'Huyết thanh',N'µmol/L',45000,60),
('XN05',N'Ure',N'Sinh hóa',N'Huyết thanh',N'mmol/L',50000,60),
('XN06',N'Creatinin',N'Sinh hóa',N'Huyết thanh',N'µmol/L',55000,60),
('XN07',N'ALT',N'Sinh hóa',N'Huyết thanh',N'U/L',60000,60),
('XN08',N'AST',N'Sinh hóa',N'Huyết thanh',N'U/L',65000,60);

INSERT dbo.PhieuXetNghiem (MaPhieu, MaBN, NgayLap, MaNVLap, TrangThai) VALUES
('P01','BN01','2026-12-01T08:00:00','NV02',N'Đã trả kết quả'),
('P02','BN02','2026-12-02T08:00:00','NV02',N'Đã trả kết quả'),
('P03','BN01','2026-12-03T08:00:00','NV02',N'Chờ lấy mẫu');

INSERT dbo.ChiTietPhieuXetNghiem (MaPhieu, MaXN, DonGia)
SELECT d.MaPhieu, x.MaXN, x.DonGia
FROM (VALUES ('P01','XN01'),('P01','XN02'),('P02','XN03'),('P03','XN04')) d(MaPhieu,MaXN)
JOIN dbo.LoaiXetNghiem x ON x.MaXN = d.MaXN;

INSERT dbo.MauXetNghiem (MaMau,MaPhieu,LoaiMau,ThoiGianLayMau,MaNVLayMau,TrangThai) VALUES
('M01','P01',N'Huyết thanh','2026-12-01T08:15:00','NV03',N'Đã xử lý'),
('M02','P02',N'Huyết thanh','2026-12-02T08:15:00','NV03',N'Đã xử lý');

INSERT dbo.KetQuaXetNghiem (MaKQ,MaPhieu,MaXN,MaMau,KetQua,DonVi,MaNVThucHien,NgayThucHien) VALUES
('K01','P01','XN01','M01',N'5.1',N'mmol/L','NV03','2026-12-01T09:10:00'),
('K02','P01','XN02','M01',N'4.2',N'mmol/L','NV03','2026-12-01T09:15:00'),
('K03','P02','XN03','M02',N'1.3',N'mmol/L','NV03','2026-12-02T09:15:00');

INSERT dbo.HoaDon (MaHD,MaPhieu,TongTien)
SELECT CASE MaPhieu WHEN 'P01' THEN 'HD01' ELSE 'HD02' END, MaPhieu, SUM(ThanhTien)
FROM dbo.ChiTietPhieuXetNghiem WHERE MaPhieu IN ('P01','P02') GROUP BY MaPhieu;

UPDATE dbo.HoaDon SET TrangThai=N'Đã thanh toán', NgayThanhToan='2026-12-01T09:40:00',
    PhuongThucThanhToan=N'Tiền mặt', MaNVThu='NV02' WHERE MaHD='HD01';

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
