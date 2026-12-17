# BIÊN BẢN NGHIỆM THU TỔNG THỂ VÀ XÁC NHẬN SẴN SÀNG DEMO

**Ngày lập:** 2026-12-17  
**Trạng thái tài liệu:** Rà soát chỉ đọc cuối kỳ (Giai đoạn 17)

---

## 1. Thông tin dự án

- **Tên đề tài:** Xây dựng ứng dụng Windows Forms quản lý hoạt động xét nghiệm y tế tại phòng khám
- **Solution:** `D:\Quản Lí Xét Nghiệm\QL_XetNghiem.sln`
- **Project:** `D:\Quản Lí Xét Nghiệm\QL_XetNghiem\QL_XetNghiem.csproj`
- **Database:** `QL_XETNGHIEM` trên Server `DESKTOP-5I1IV8P`

---

## 2. Mục tiêu và phạm vi nghiệm thu

- Rà soát tính nhất quán giữa kết quả kiểm thử tự động, kiểm thử E2E, kiểm thử Desktop UI và bằng chứng thực tế trong Giai đoạn 16.
- Đánh giá mức độ hoàn thiện của toàn bộ 12 module chức năng (Giai đoạn 1–15), độ toàn vẹn của 9 bảng SQL Server và mức độ sẵn sàng cho buổi demo / bảo vệ đồ án.

---

## 3. Môi trường kỹ thuật

- **Nền tảng:** C# Windows Forms, .NET Framework 4.7.2, ADO.NET (`System.Data.SqlClient`).
- **Thư viện giao diện & biểu đồ:** `System.Windows.Forms`, `System.Windows.Forms.DataVisualization` (built-in .NET 4.7.2), `System.Drawing.Printing` (không cài NuGet ngoài).
- **Cơ sở dữ liệu:** SQL Server `16.00.1000` (Windows Authentication via `App.config`).
- **Trình biên dịch:** `MSBuild.exe` (Visual Studio Community 2026).

---

## 4. Danh sách chức năng đã triển khai & Trạng thái nghiệm thu

| STT | Nhóm chức năng | Thành phần chính | Trạng thái | Bằng chứng | Hạn chế ghi nhận |
|---:|---|---|---|---|---|
| 1 | Đăng nhập & Đăng xuất | `frmDangNhap`, `TaiKhoanDAL.DangNhap`, `UserSession`, `Program.cs` | **Đạt** | `R01`, `U01` (`U01_01_login.png`) | Mật khẩu lưu dạng rõ phục vụ demo |
| 2 | Phân quyền 3 vai trò | `frmMain.ApplyPermissions`, `OnLoad` từng form, DAL guards | **Đạt** | `R02`, `U01.4–U01.5`, `R05–R06` | — |
| 3 | Quản lý bệnh nhân | `frmBenhNhan`, `BenhNhanDAL`, `BenhNhan` | **Đạt** | `R03`, `W01`, `W05.01` | — |
| 4 | Quản lý nhân viên | `frmNhanVien`, `NhanVienDAL`, `NhanVien` | **Đạt** | `R03`, `R04.1`, `W02` | — |
| 5 | Quản lý loại xét nghiệm | `frmLoaiXetNghiem`, `LoaiXetNghiemDAL`, `LoaiXetNghiem` | **Đạt** | `R03`, `R04.2`, `W03` | — |
| 6 | Quản lý phiếu xét nghiệm | `frmPhieuXetNghiem`, `PhieuXetNghiemDAL`, `PhieuXetNghiem`, `ChiTietPhieuXetNghiem` | **Đạt** | `R03`, `R04.3`, `W05.02–W05.06` | — |
| 7 | Quản lý mẫu xét nghiệm | `frmMauXetNghiem`, `MauXetNghiemDAL`, `MauXetNghiem` | **Đạt** | `R03`, `R04.4`, `W05.04–W05.08` | — |
| 8 | Quản lý kết quả xét nghiệm | `frmKetQuaXetNghiem`, `KetQuaXetNghiemDAL`, `KetQuaXetNghiem` | **Đạt** | `R03`, `R04.5`, `W05.07–W05.14` | Chưa có nút chuyển `Hoàn thành` → `Đã trả kết quả` |
| 9 | Quản lý hóa đơn & thanh toán | `frmHoaDon`, `HoaDonDAL`, `HoaDon` | **Đạt** | `R03`, `R04.6`, `W05.03`, `W05.15–W05.16` | Không hỗ trợ hủy thanh toán/hoàn tiền |
| 10 | Quản lý tài khoản | `frmTaiKhoan`, `TaiKhoanDAL`, `TaiKhoan` | **Đạt** | `R03`, `W04` | Không xóa cứng; bảo vệ Admin cuối cùng |
| 11 | Tra cứu tổng hợp | `frmTraCuu`, `TraCuuDAL` | **Đạt** | `R05`, `W05.17–W05.19`, `U02` | — |
| 12 | Thống kê & In báo cáo | `frmThongKe`, `ThongKeDAL`, `PrintPreviewDialog` | **Đạt** | `R06`, `W05.20–W05.21`, `U03`, `U04` | `U04.DPI` ở mức DPI khác chưa thử (`BLOCKED`) |

---

## 5. Tổng hợp kết quả kiểm thử Giai đoạn 16

Đối chiếu từ [BAO_CAO_KIEM_THU_GIAI_DOAN_16.md](file:///d:/Quản%20Lí%20Xét%20Nghiệm/BAO_CAO_KIEM_THU_GIAI_DOAN_16.md) và [BAO_CAO_NGHIEM_THU_UI_GIAI_DOAN_16.md](file:///d:/Quản%20Lí%20Xét%20Nghiệm/BAO_CAO_NGHIEM_THU_UI_GIAI_DOAN_16.md):

| Nhóm kiểm thử | Loại | Tổng thực hiện | PASS | FAIL | BLOCKED |
|---|---|---:|---:|---:|---:|
| `R01–R07` | Tự động chỉ đọc & hồi quy | 27 | 27 | 0 | 0 |
| `W01–W04` | Tự động CRUD tạm + cleanup | 14 | 14 | 0 | 0 |
| `W05` | Luồng xuyên suốt E2E + cleanup | 28 | 28 | 0 | 0 |
| `U01–U04` | Desktop UI thực tế (UIA + chuột Win32) | 13 | 13 | 0 | 1 (`U04.DPI`) |
| **Tổng cộng** | | **82** | **82** | **0** | **1 (`U04.DPI`)** |

- **Build cuối cùng:** `0 Errors, 0 Warnings` (`QL_XetNghiem.exe`).

---

## 6. Đối chiếu Database và Bằng chứng

- **Báo cáo nguồn:**
  - `D:\Quản Lí Xét Nghiệm\BAO_CAO_KIEM_THU_GIAI_DOAN_16.md`
  - `D:\Quản Lí Xét Nghiệm\BAO_CAO_NGHIEM_THU_UI_GIAI_DOAN_16.md`
- **Ảnh chụp màn hình UI thực tế:** Đủ **13 file `.png`** tại `C:\Users\Hii\.gemini\antigravity\brain\6ee36c4d-5e62-4ec6-83fb-f1e844afa325\scratch\ui_screenshots\`.
- **Backup SQL Server:** Thực hiện `BACKUP DATABASE [QL_XETNGHIEM]` và `RESTORE VERIFYONLY` thành công tại `D:\Program Files\Microsoft SQL Server\MSSQL16.MSSQLSERVER\MSSQL\Backup\QL_XETNGHIEM_preW05.bak` *(lưu ý: tài khoản Windows hiện tại không có quyền NTFS đọc trực tiếp thư mục `MSSQL\Backup`, việc xác thực file `.bak` được thực hiện qua lệnh `RESTORE VERIFYONLY` của SQL Server)*.
- **Toàn vẹn dữ liệu sau toàn bộ quá trình nghiệm thu:**
  - `BenhNhan`: 10 | `ChiTietPhieuXetNghiem`: 4 | `HoaDon`: 2 | `KetQuaXetNghiem`: 3 | `LoaiXetNghiem`: 8 | `MauXetNghiem`: 2 | `NhanVien`: 5 | `PhieuXetNghiem`: 3 | `TaiKhoan`: 3 (khớp 100% baseline).
  - 7 mã thử `W05` (`BN11`, `P04`, `M03`, `M04`, `K04`, `K05`, `HD03`): đã cleanup sạch (`COUNT(*) = 0`).
  - `DBCC CHECKCONSTRAINTS WITH ALL_CONSTRAINTS`: **0 vi phạm**.
  - Source code và dữ liệu mẫu không bị thay đổi.

---

## 7. Các hạn chế còn tồn tại

1. **Bảo mật mật khẩu demo:** `TaiKhoan.MatKhau` lưu và so sánh chuỗi rõ phân biệt hoa/thường (chỉ phù hợp phạm vi demo đồ án; cần nâng cấp hàm băm kèm salt nếu đưa vào vận hành thực tế).
2. **Phạm vi quy trình chưa mở rộng:** Chưa có nút chuyển thủ công từ `Hoàn thành` sang `Đã trả kết quả` và chưa có chức năng hủy thanh toán / hoàn tiền (theo đúng phạm vi thiết kế đã duyệt).
3. **Thao tác CRUD qua chuột trên Desktop UI:** Nhóm `W01–W05` kiểm thử đầy đủ qua DAL/logic ứng dụng, trong khi tương tác UI thực tế `U01–U04` tập trung vào luồng đăng nhập/đăng xuất, phân quyền, tra cứu chi tiết, thống kê, `Chart` và `PrintPreviewDialog`.

---

## 8. Các nội dung chưa kiểm thử hoặc BLOCKED

- **`U04.DPI` — Kiểm thử ở các mức DPI Windows khác (125%, 150%, ...):** **BLOCKED** (chưa đổi thiết lập DPI hệ thống để kiểm chứng co giãn giao diện ở các độ phân giải khác nhau).

---

## 9. Đánh giá mức độ ổn định

- Kiến trúc 3 lớp rõ ràng (`Models`, `DAL`, `Forms`), tất cả thao tác ghi đều dùng `SqlParameter` và transaction `IsolationLevel.Serializable` kèm khóa chống xung đột (`TABLOCKX`/`UPDLOCK`/`HOLDLOCK`) và optimistic concurrency.
- Ứng dụng đạt mức ổn định cao trên dữ liệu hiện tại: **82/82 ca kiểm thử đã thực hiện đều PASS**, không phát sinh lỗi runtime, lỗi SQL hay sai lệch trạng thái.

---

## 10. Đánh giá mức độ sẵn sàng demo & Rủi ro khi trình bày

- **Rủi ro kết nối SQL Server:** Nếu máy trình chiếu khác server `DESKTOP-5I1IV8P` hoặc dịch vụ SQL Server chưa chạy, cần cập nhật `App.config` trước khi mở app.
- **Rủi ro nhập liệu khi demo:** Nếu demo tạo thêm dữ liệu mới (bệnh nhân, phiếu, mẫu, kết quả, hóa đơn), các số liệu thống kê/tra cứu sẽ thay đổi theo dữ liệu mới; nên dùng tên/mã rõ ràng hoặc giữ bản backup `.bak` để khôi phục về trạng thái mẫu sạch sau khi demo.
- **Rủi ro màn hình máy chiếu DPI cao:** Do `U04.DPI` chưa kiểm thử ở mức DPI khác 100%, nên kiểm tra nhanh hiển thị trên màn hình/máy chiếu trước giờ bảo vệ.

---

## 11. Danh sách việc cần chuẩn bị trước khi bảo vệ

1. Kiểm tra dịch vụ SQL Server (`MSSQLSERVER`) đang chạy và kết nối được tới `QL_XETNGHIEM`.
2. Chuẩn bị sẵn 3 tài khoản demo (`admin` / `Demo123`, `tiepnhan` / `Demo123`, `xetnghiem` / `Demo123`).
3. Chạy thử 1 lượt ứng dụng trên đúng màn hình/máy chiếu sẽ dùng để bảo vệ.
4. Chuẩn bị kịch bản demo xuyên suốt (Tiếp nhận bệnh nhân → Lập phiếu → Kỹ thuật viên lấy mẫu & nhập kết quả → Tiếp nhận lập & thanh toán hóa đơn → Admin tra cứu & xem/in thống kê).
5. Chuẩn bị giải thích rõ 2 giới hạn thiết kế đã thống nhất: mật khẩu rõ cho mục đích demo và chưa có hoàn tiền / chuyển tay sang `Đã trả kết quả`.

---

## 12. Kết luận nghiệm thu

**Kết luận:** **Đủ điều kiện demo có lưu ý.**

Dự án **QL_XetNghiem** đã hoàn thiện đầy đủ 12 module chức năng (Giai đoạn 1–15), build sạch **0 Errors, 0 Warnings**, đạt **82/82 ca kiểm thử PASS** (69 ca tự động + 13 ca tương tác Desktop UI thực tế có 13 ảnh bằng chứng), bảo toàn nguyên vẹn 9 bảng dữ liệu mẫu với `0` vi phạm ràng buộc, sẵn sàng bước vào giai đoạn chuẩn bị bảo vệ đồ án với các lưu ý đã nêu tại Mục 7, 8 và 10.
