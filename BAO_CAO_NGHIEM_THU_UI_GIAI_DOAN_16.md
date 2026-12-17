# BÁO CÁO NGHIỆM THU GIAO DIỆN THỰC TẾ (U01–U04) — GIAI ĐOẠN 16

**Đề tài:** Xây dựng ứng dụng Windows Forms quản lý hoạt động xét nghiệm y tế tại phòng khám  
**Ứng dụng:** `D:\Quản Lí Xét Nghiệm\QL_XetNghiem\bin\Debug\QL_XetNghiem.exe`  
**Ngày thực hiện:** 2026-12-17

---

## 1. Môi trường kiểm thử & Cách tương tác Desktop UI

- **Phiên Windows:** Interactive Desktop Session (`UserInteractive = True`, `SessionId = 1`).
- **Cách tương tác thực tế:** Chạy tiến trình thật `QL_XetNghiem.exe` trên Desktop Windows, điều khiển trực tiếp từ bên ngoài qua **Windows UI Automation (`UIAutomationClient`)**, sự kiện chuột Win32 (`SetCursorPos` + `mouse_event` double-click), thay đổi kích thước cửa sổ (`MoveWindow`), và chụp ảnh màn hình thật bằng `Graphics.CopyFromScreen` (không gọi hàm nội bộ, không sửa source code, không ghi dữ liệu).
- **Thư mục chứa 13 ảnh chụp màn hình bằng chứng:**  
  `C:\Users\Hii\.gemini\antigravity\brain\6ee36c4d-5e62-4ec6-83fb-f1e844afa325\scratch\ui_screenshots\`

---

## 2. Kết quả từng ca kiểm thử giao diện thực tế (`U01–U04`)

| Mã ca | Mô tả thao tác thực tế | Kết quả mong đợi | Kết quả thực tế | Trạng thái | Bằng chứng ảnh |
|---|---|---|---|---|---|
| `U01.1` | Mở app, nhập `admin` / `Demo123`, bấm `Đăng nhập` | Mở `frmMain` hiển thị đầy đủ 12 nút | Mở `frmMain`, hiển thị `"Nhân viên mẫu A - Quản trị viên"` và đủ menu | **PASS** | `U01_01_login.png`, `U01_02_main_admin.png` |
| `U01.2` | Bấm `Đăng xuất` → chọn `No` | Vẫn ở phiên `admin` trên `frmMain` | Cửa sổ `frmMain` giữ nguyên | **PASS** | — |
| `U01.3` | Bấm `Đăng xuất` → chọn `Yes` | Quay về màn hình `frmDangNhap` | Quay về đúng `Đăng nhập \| Quản lý xét nghiệm` | **PASS** | — |
| `U01.4` | Đăng nhập `tiepnhan` / `Demo123`, kiểm tra menu, đăng xuất | Hiện Bệnh nhân, Phiếu, Hóa đơn, Tra cứu, Thống kê | Hiển thị đúng 7 nút (gồm Trang chủ, Đăng xuất), ẩn Nhân viên/Mẫu/KQ/Tài khoản | **PASS** | `U01_03_main_tiepnhan.png` |
| `U01.5` | Đăng nhập `xetnghiem` / `Demo123`, kiểm tra menu, đăng xuất | Hiện Mẫu, Kết quả, Tra cứu, Thống kê | Hiển thị đúng 6 nút (gồm Trang chủ, Đăng xuất), ẩn Bệnh nhân/Hóa đơn/Tài khoản | **PASS** | `U01_04_main_xetnghiem.png` |
| `U02.1–U02.3` | Mở `Tra cứu` (`admin`) → tab `Phiếu xét nghiệm` → tìm `P01` → **double-click chuột thật** vào dòng `P01` → đóng modal | Mở hộp thoại `Chi tiết phiếu P01` chứa `XN01`, `XN02` | Mở đúng hộp thoại `Chi tiết phiếu P01` với `XN01` (30000.00) và `XN02` (35000.00); đóng sạch | **PASS** | `U02_01_tracuu_P01.png`, `U02_02_chitiet_P01.png` |
| `U03.1–U03.2` | Mở `Thống kê` (`admin`) → bấm `In báo cáo` → đóng bằng `Close` → mở lại → đóng bằng `X` | `PrintPreviewDialog` mở, hiển thị nội dung tiếng Việt, đóng sạch không in ra máy in | Mở, hiển thị đầy đủ 4 mục báo cáo, đóng sạch bằng cả `Close` và `X` | **PASS** | `U03_01_thongke_admin.png`, `U03_02_printpreview_admin.png` |
| `U03.3` | Mở `Thống kê` & `PrintPreviewDialog` bằng `tiepnhan` | Chỉ thấy Bệnh nhân/Phiếu/Hóa đơn/Doanh thu (4 thẻ, 2 tab) | Đúng 4 thẻ, 2 tab (`Phiếu xét nghiệm`, `Doanh thu`), không có Mẫu/KQ | **PASS** | `U03_03_thongke_tiepnhan.png`, `U03_04_printpreview_tiepnhan.png` |
| `U03.4` | Mở `Thống kê` & `PrintPreviewDialog` bằng `xetnghiem` | Chỉ thấy Phiếu/Mẫu/Kết quả (3 thẻ, 2 tab), không có tài chính | Đúng 3 thẻ, 2 tab (`Phiếu xét nghiệm`, `Xét nghiệm & Mẫu`), không có Bệnh nhân/Doanh thu | **PASS** | `U03_05_thongke_xetnghiem.png`, `U03_06_printpreview_xetnghiem.png` |
| `U04.1` | Kiểm tra trực quan tiếng Việt, `DataGridView`, `Chart` và resize `frmMain` lên `1140x720` | Không che nút, không vỡ bố cục, biểu đồ và lưới hiển thị rõ | Hiển thị rõ nét, tiếng Việt đầy đủ dấu, biểu đồ cột & lưới hiển thị sạch | **PASS** | `U04_01_resized_1140x720.png` |
| `U04.DPI` | Kiểm tra trên thiết lập DPI Windows khác | Đánh giá co giãn ở các mức DPI khác (125%, 150%) | Chưa thay đổi thiết lập DPI hệ thống để thử nghiệm | **BLOCKED** | Giới hạn môi trường kiểm thử |

---

## 3. Lỗi phát hiện & Giới hạn môi trường

- **Lỗi giao diện / treo / mất focus:** **Không phát hiện lỗi nào** trong 13 bước tương tác Desktop UI thực tế (`13/13 PASS`).
- **Ca chưa thực hiện được (`BLOCKED`):** Kiểm thử trên **mức DPI hệ thống khác** (`U04.DPI`) do giữ nguyên thiết lập DPI hiện hành của máy.

---

## 4. Xác nhận toàn vẹn Source Code & Database

- **Source code:** Không chỉnh sửa bất kỳ file nào trong quá trình nghiệm thu UI.
- **Database `QL_XETNGHIEM`:** Đối chiếu số dòng 9 bảng sau khi chạy UI test vẫn khớp nguyên vẹn baseline (`BenhNhan: 10`, `ChiTietPhieuXetNghiem: 4`, `HoaDon: 2`, `KetQuaXetNghiem: 3`, `LoaiXetNghiem: 8`, `MauXetNghiem: 2`, `NhanVien: 5`, `PhieuXetNghiem: 3`, `TaiKhoan: 3`).
