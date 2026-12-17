# BÁO CÁO KIỂM THỬ TỔNG THỂ, HỒI QUY VÀ NGHIỆM THU — GIAI ĐOẠN 16

**Đề tài:** Xây dựng ứng dụng Windows Forms quản lý hoạt động xét nghiệm y tế tại phòng khám  
**Solution:** `D:\Quản Lí Xét Nghiệm\QL_XetNghiem.sln`  
**Project:** `D:\Quản Lí Xét Nghiệm\QL_XetNghiem\QL_XetNghiem.csproj`  
**Ngày lập báo cáo:** 2026-12-17

---

## 1. Môi trường & Phạm vi kiểm thử

- **Công nghệ:** C# Windows Forms, .NET Framework 4.7.2, ADO.NET (`System.Data.SqlClient`), `System.Windows.Forms.DataVisualization`, `System.Drawing.Printing`.
- **Trình biên dịch:** `MSBuild.exe` (Visual Studio Community 2026).
- **Cơ sở dữ liệu:** SQL Server `16.00.1000`, Server `DESKTOP-5I1IV8P`, Database `QL_XETNGHIEM` (Windows Authentication).
- **Phạm vi:** Toàn bộ 12 Forms, 11 lớp DAL và 10 Models từ Giai đoạn 1 đến Giai đoạn 15 (`frmDangNhap`, `frmMain`, `frmBenhNhan`, `frmNhanVien`, `frmLoaiXetNghiem`, `frmPhieuXetNghiem`, `frmMauXetNghiem`, `frmKetQuaXetNghiem`, `frmHoaDon`, `frmTaiKhoan`, `frmTraCuu`, `frmThongKe`).

---

## 2. Phân biệt loại hình kiểm thử & Tổng hợp kết quả

| Loại hình kiểm thử | Nhóm ca | Tổng ca | PASS | FAIL | Trạng thái |
|---|---|---:|---:|---:|---|
| **Kiểm thử tự động chỉ đọc & hồi quy** | `R01–R07` | 27 | 27 | 0 | **Đạt** |
| **Kiểm thử tự động CRUD đơn lẻ có dữ liệu tạm + cleanup** | `W01–W04` | 14 | 14 | 0 | **Đạt** |
| **Kiểm thử luồng xuyên suốt E2E qua DAL/ứng dụng + cleanup** | `W05` | 28 | 28 | 0 | **Đạt** |
| **Tổng cộng kiểm thử tự động** | `R01–R07, W01–W05` | **69** | **69** | **0** | **69/69 PASS** |
| **Nghiệm thu thao tác giao diện trực tiếp (Desktop UI)** | `U01–U04` | 4 | 0 | 0 | **CHỜ THAO TÁC TRỰC TIẾP** |

> **Lưu ý minh bạch:** Báo cáo **không** ghi nhận `PASS` cho các thao tác chuột/giao diện tương tác trực tiếp (`U01–U04`) khi chưa thực hiện thao tác thực tế trên desktop.

---

## 3. Kết quả Build

- **Lệnh:** `MSBuild QL_XetNghiem.sln /t:Rebuild /p:Configuration=Debug /v:minimal /nologo`
- **Kết quả:** **Thành công** (`EXITCODE = 0`, **0 Errors, 0 Warnings**).
- **Đầu ra:** `D:\Quản Lí Xét Nghiệm\QL_XetNghiem\bin\Debug\QL_XetNghiem.exe`.

---

## 4. Chi tiết kết quả kiểm thử tự động (69/69 PASS)

### 4.1. Nhóm Auto-RO (`R01–R07` — 27/27 PASS, 0 FAIL)
- **`R01` (Đăng nhập & Session):** Đăng nhập thành công 3 tài khoản mẫu (`admin`, `tiepnhan`, `xetnghiem`); từ chối sai mật khẩu phân biệt hoa/thường (`demo123`) và tài khoản không tồn tại (`3/3 PASS`).
- **`R02` (Phân quyền `frmMain`):** Kiểm tra trạng thái hiển thị của 10 nút chức năng cho cả 3 vai trò `Admin`, `TiepNhan`, `XetNghiem` (`3/3 PASS`).
- **`R03` (Hồi quy khởi tạo 12 Forms):** `CreateControl()` và `OnLoad` sạch cho toàn bộ 12 form (`frmDangNhap`, `frmMain`, `frmBenhNhan`, `frmNhanVien`, `frmLoaiXetNghiem`, `frmPhieuXetNghiem`, `frmMauXetNghiem`, `frmKetQuaXetNghiem`, `frmHoaDon`, `frmTaiKhoan`, `frmTraCuu`, `frmThongKe`) (`12/12 PASS`).
- **`R04` (Bảo vệ dữ liệu lịch sử):** `NV01` và `XN01` có `CoThamChieu = true`; chặn xóa `P01`, `M01`, `K01`, `HD01` (`6/6 PASS`).
- **`R05–R06` (Tra cứu & Thống kê/In):** `TraCuuDAL` và `ThongKeDAL` chặn `XetNghiem` truy vấn hóa đơn/doanh thu; `PrintDocument.OnPrintPage` render 33 dòng báo cáo ra `Bitmap` sạch (`3/3 PASS`).

### 4.2. Nhóm Auto-Write CRUD đơn lẻ (`W01–W04` — 14/14 PASS, 0 FAIL)
- **`W01` (`BenhNhanDAL` — `BN11`):** Thêm, sửa, tìm theo CCCD, xóa dọn sạch (`4/4 PASS`).
- **`W02` (`NhanVienDAL` — `NV06`):** Thêm, khóa `TrangThai = 0`, xóa dọn sạch (`3/3 PASS`).
- **`W03` (`LoaiXetNghiemDAL` — `XN09`):** Thêm, cập nhật đơn giá, xóa dọn sạch (`3/3 PASS`).
- **`W04` (`TaiKhoanDAL` — `TK04` gắn `NV04`):** Tạo tài khoản, đăng nhập, đặt lại mật khẩu, đăng nhập mật khẩu mới, dọn sạch đúng `WHERE MaTK = 'TK04' AND MaNV = 'NV04'` (`4/4 PASS`).

### 4.3. Nhóm kiểm thử luồng xuyên suốt E2E (`W05` — 28/28 PASS, 0 FAIL)
Thực hiện qua các lớp DAL và logic ứng dụng thực tế:
1. `TiepNhan` tạo bệnh nhân `BN11`, lập phiếu `P04` (`XN01` x1 + `XN02` x2 = `100,000.00`), kiểm tra chặn lập hóa đơn khi `P04` đang `Chờ lấy mẫu` (`3/3 PASS`).
2. `XetNghiem` lấy mẫu `M03` (`P04` tự chuyển `Đã lấy mẫu` và khóa xóa `P04`), chuyển `M03` sang `Không đạt`, kiểm tra chặn nhập kết quả trên `M03`, lấy lại mẫu `M04` (`5/5 PASS`).
3. `XetNghiem` nhập `K04` (`"5.4"`) → `M04` sang `Đang xử lý`, `P04` sang `Đang xét nghiệm`; nhập `K05` (`"Bình thường (< 5.2)"`) → `M04` sang `Đã xử lý`, `P04` sang `Hoàn thành` (`6/6 PASS`).
4. `TiepNhan` tạo hóa đơn `HD03` (giảm `10,000.00` → thực thu `90,000.00`) và thanh toán `Tiền mặt` (`NV02`) (`2/2 PASS`).
5. `Admin` đối chiếu `TraCuuDAL` (`BN11`, `P04` có 2 dòng chi tiết, `HD03` `Đã thanh toán`), `ThongKeDAL` (`TongBenhNhan = 11`, `TongPhieu = 4`, `DoanhThuDaThu = 155,000.00`, `TienChoThanhToan = 40,000.00`) và `BuildReportLines()` (`5/5 PASS`).
6. Cleanup ngược thứ tự khóa ngoại: `HD03` (`DELETE WHERE MaHD='HD03' AND MaPhieu='P04'`) → `K05` → `K04` → `M04` → `M03` → `P04` → `BN11` (`7/7 PASS`).

---

## 5. Bằng chứng Backup, Dọn dẹp & Toàn vẹn Database

- **File Backup trước W05:** `D:\Program Files\Microsoft SQL Server\MSSQL16.MSSQLSERVER\MSSQL\Backup\QL_XETNGHIEM_preW05.bak`
- **`BACKUP DATABASE [QL_XETNGHIEM]`:** **OK**
- **`RESTORE VERIFYONLY`:** **OK**
- **Kiểm tra 7 mã thử sau cleanup (`BN11`, `P04`, `M03`, `M04`, `K04`, `K05`, `HD03`):** tất cả đều có `COUNT(*) = 0`.
- **`DBCC CHECKCONSTRAINTS WITH ALL_CONSTRAINTS`:** **0 vi phạm**.

| Bảng | Baseline ban đầu | Sau kiểm thử & cleanup | Khớp |
|---|---:|---:|---|
| `BenhNhan` | 10 | 10 | Khớp |
| `ChiTietPhieuXetNghiem` | 4 | 4 | Khớp |
| `HoaDon` | 2 | 2 | Khớp |
| `KetQuaXetNghiem` | 3 | 3 | Khớp |
| `LoaiXetNghiem` | 8 | 8 | Khớp |
| `MauXetNghiem` | 2 | 2 | Khớp |
| `NhanVien` | 5 | 5 | Khớp |
| `PhieuXetNghiem` | 3 | 3 | Khớp |
| `TaiKhoan` | 3 | 3 | Khớp |

---

## 6. Trạng thái kiểm thử giao diện trực tiếp (`U01–U04`)

| Mã | Nội dung cần thao tác trực tiếp trên Desktop UI | Trạng thái |
|---|---|---|
| `U01` | Vòng lặp `frmDangNhap` → `frmMain` → `Đăng xuất` (`No`/`Yes`) → đăng nhập lại bằng vai trò khác | **CHỜ THAO TÁC TRỰC TIẾP** |
| `U02` | Nhấp đúp dòng phiếu `P01` trong `frmTraCuu` để mở hộp thoại `Chi tiết phiếu P01` | **CHỜ THAO TÁC TRỰC TIẾP** |
| `U03` | Bấm `In báo cáo` trong `frmThongKe` để kiểm tra `PrintPreviewDialog` (xem trang, đóng, in) cho từng vai trò | **CHỜ THAO TÁC TRỰC TIẾP** |
| `U04` | Kiểm tra trực quan bố cục, tiếng Việt có dấu, biểu đồ `Chart`, resize cửa sổ ở DPI thực tế | **CHỜ THAO TÁC TRỰC TIẾP** |

---

## 7. Lỗi phát hiện & Hạn chế ghi nhận

- **Lỗi chức năng/nghiệp vụ:** Không phát hiện lỗi nào qua 69 ca kiểm thử tự động (`0 FAIL`).
- **Hạn chế còn tồn tại (đã ghi nhận theo phạm vi đồ án):**
  1. `TaiKhoan.MatKhau` hiện lưu và so sánh mật khẩu rõ để phục vụ dữ liệu demo (`TK01`–`TK03`); môi trường triển khai thực tế cần nâng cấp lên hàm băm kèm salt.
  2. Chưa có nút chuyển trạng thái phiếu từ `Hoàn thành` sang `Đã trả kết quả` và chưa có chức năng hủy thanh toán/hoàn tiền (đã thống nhất nằm ngoài phạm vi Giai đoạn 1–15).
  3. Các thao tác chuột trực tiếp `U01–U04` cần người dùng chạy ứng dụng và kiểm tra trực quan trước khi chốt nghiệm thu cuối cùng.

---

## 8. Đánh giá mức độ sẵn sàng nghiệm thu

- **Về kỹ thuật, nghiệp vụ, phân quyền và toàn vẹn dữ liệu:** **ĐẠT** (Build `0 Errors, 0 Warnings`, `69/69` kiểm thử tự động `PASS`, 9 bảng khớp baseline, `DBCC CHECKCONSTRAINTS = 0`).
- **Điều kiện hoàn tất nghiệm thu cuối:** Thực hiện nhanh 4 thao tác kiểm tra trực quan `U01–U04` trên giao diện desktop thực tế.
