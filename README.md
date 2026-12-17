# Quản lý Hoạt động Xét nghiệm Y tế tại Phòng khám (`QL_XetNghiem`)

## A. Giới thiệu

**Xây dựng ứng dụng Windows Forms quản lý hoạt động xét nghiệm y tế tại phòng khám** là đồ án phát triển phần mềm desktop hỗ trợ số hóa quy trình tiếp nhận bệnh nhân, lập phiếu chỉ định, lấy mẫu, nhập kết quả, thu phí xét nghiệm, tra cứu và thống kê báo cáo.

- **Bài toán giải quyết:** Quản lý xuyên suốt vòng đời một lượt xét nghiệm tại phòng khám, đảm bảo liên kết chặt chẽ giữa bệnh nhân, phiếu xét nghiệm, mẫu bệnh phẩm, kết quả và hóa đơn thanh toán, đồng thời bảo toàn dữ liệu lịch sử (giá tại thời điểm lập phiếu, đơn vị và khoảng tham chiếu tại thời điểm nhập kết quả).
- **Đối tượng sử dụng:** Quản trị viên (`Admin`), Nhân viên tiếp nhận (`TiepNhan`) và Kỹ thuật viên / Nhân viên xét nghiệm (`XetNghiem`).

---

## B. Công nghệ sử dụng

- **Ngôn ngữ & Nền tảng:** C#, Windows Forms, .NET Framework 4.7.2
- **Truy cập dữ liệu:** ADO.NET (`System.Data.SqlClient`), truy vấn tham số hóa và giao dịch (`IsolationLevel.Serializable`)
- **Cơ sở dữ liệu:** Microsoft SQL Server (Windows Authentication)
- **Biểu đồ & In ấn:** `System.Windows.Forms.DataVisualization` (built-in .NET 4.7.2) và `System.Drawing.Printing` (`PrintDocument`, `PrintPreviewDialog`)
- **Môi trường phát triển:** Visual Studio Community (khuyến nghị 2022/2026 hỗ trợ .NET Framework 4.7.2)

---

## C. Chức năng chính

1. **Đăng nhập & Đăng xuất:** Xác thực tài khoản, lưu phiên làm việc (`UserSession`), chuyển đổi tài khoản khi đăng xuất.
2. **Phân quyền theo vai trò:** Kiểm soát hiển thị menu trên `frmMain`, phòng thủ khi mở từng form con và kiểm tra quyền tại tầng DAL.
3. **Quản lý bệnh nhân:** Thêm, sửa, xóa, tìm kiếm bệnh nhân; kiểm tra trùng CCCD, SĐT, ràng buộc xóa khi đã có phiếu.
4. **Quản lý nhân viên:** Thêm, sửa, xóa, khóa/mở khóa nhân viên; chặn xóa khi đã phát sinh dữ liệu liên quan.
5. **Quản lý loại xét nghiệm:** Quản lý danh mục xét nghiệm, nhóm, loại mẫu, đơn vị tính, giá trị tham chiếu, đơn giá và trạng thái hoạt động.
6. **Quản lý phiếu xét nghiệm:** Lập phiếu đa dòng xét nghiệm, tự tính tổng tiền dự kiến, lưu snapshot đơn giá tại thời điểm lập, khóa sửa/xóa khi đã phát sinh mẫu, kết quả hoặc hóa đơn.
7. **Quản lý mẫu xét nghiệm:** Tạo mẫu từ phiếu hợp lệ, chống trùng mẫu hiệu lực cùng loại, xử lý mẫu `Không đạt` và lấy lại mẫu, tự đồng bộ trạng thái phiếu.
8. **Quản lý kết quả xét nghiệm:** Nhập kết quả (hỗ trợ cả dạng số và chuỗi/ký hiệu), lưu snapshot đơn vị và giá trị tham chiếu, tự đồng bộ trạng thái mẫu và phiếu, khóa sửa/xóa khi phiếu đã trả kết quả.
9. **Quản lý hóa đơn & thanh toán:** Lập hóa đơn cho phiếu đủ điều kiện (`Hoàn thành` hoặc `Đã trả kết quả`), tính tổng tiền từ chi tiết phiếu, áp dụng giảm giá, thanh toán (`Tiền mặt` / `Chuyển khoản`), khóa thao tác sau khi đã thanh toán.
10. **Quản lý tài khoản:** Tạo tài khoản cho nhân viên chưa có tài khoản, sửa vai trò, khóa/mở khóa, đặt lại mật khẩu, bảo vệ tài khoản `Admin` đang hoạt động cuối cùng và chống tự khóa/tự hạ quyền.
11. **Tra cứu tổng hợp:** Tra cứu chỉ đọc theo 5 nhóm (`Bệnh nhân`, `Phiếu xét nghiệm`, `Mẫu xét nghiệm`, `Kết quả xét nghiệm`, `Hóa đơn`), lọc trạng thái/ngày, xem chi tiết phiếu và tách quyền theo vai trò.
12. **Thống kê & Báo cáo:** Thẻ số liệu tổng quan, lọc theo khoảng ngày, thống kê phiếu/xét nghiệm/mẫu/doanh thu thực thu tách riêng tiền chờ thanh toán, biểu đồ cột và xem trước khi in (`PrintPreviewDialog`).

---

## D. Phân quyền

| Vai trò | Phạm vi truy cập thực tế trong ứng dụng |
|---|---|
| `Admin` | Toàn quyền quản trị danh mục (Nhân viên, Loại xét nghiệm, Tài khoản) và toàn bộ chức năng nghiệp vụ, tra cứu, thống kê |
| `TiepNhan` | Quản lý Bệnh nhân, Phiếu xét nghiệm, Hóa đơn & thanh toán; Tra cứu & Thống kê thuộc nhóm tiếp nhận/tài chính (không xem Mẫu và Kết quả) |
| `XetNghiem` | Quản lý Mẫu xét nghiệm, Kết quả xét nghiệm; Tra cứu & Thống kê thuộc nhóm chuyên môn xét nghiệm (không xem Bệnh nhân, Hóa đơn và Doanh thu) |

---

## E. Yêu cầu hệ thống

- Hệ điều hành **Windows**
- **Visual Studio** hỗ trợ **.NET Framework 4.7.2** (Desktop Development workload) hoặc **MSBuild**
- **Microsoft SQL Server** (hỗ trợ Windows Authentication)

---

## F. Hướng dẫn cài đặt và chạy

1. **Clone repository:**
   ```bash
   git clone https://github.com/hoai-khang/QL_XetNghiem.git
   ```
2. **Tạo cơ sở dữ liệu:**
   - Mở SQL Server Management Studio (SSMS) hoặc `sqlcmd`.
   - Chạy toàn bộ script [`Database/QL_XETNGHIEM.sql`](Database/QL_XETNGHIEM.sql) để tạo database `QL_XETNGHIEM`, 9 bảng và dữ liệu mẫu kiểm thử.
3. **Cấu hình chuỗi kết nối:**
   - Tham khảo file mẫu [`QL_XetNghiem/App.config.example`](QL_XetNghiem/App.config.example) (dùng `Data Source=localhost` và Windows Authentication).
   - Mở file `QL_XetNghiem/App.config` và cập nhật giá trị `Data Source=...` trong `connectionStrings` thành tên SQL Server trên máy của bạn (ví dụ `localhost`, `.`, hoặc `.\SQLEXPRESS`), giữ `Initial Catalog=QL_XETNGHIEM;Integrated Security=True;`.
4. **Mở Solution & Build:**
   - Mở file `QL_XetNghiem.sln` bằng Visual Studio.
   - Chọn cấu hình `Debug` (hoặc `Release`) và thực hiện **Build Solution** (không cần cài thêm NuGet package).
5. **Chạy ứng dụng:**
   - Nhấn `F5` hoặc `Start` để chạy `QL_XetNghiem`.
   - Sử dụng thông tin tài khoản mẫu trong script SQL cục bộ của bạn để đăng nhập và trải nghiệm các vai trò.
6. **Xử lý lỗi kết nối SQL Server thường gặp:**
   - *Không tìm thấy server / timeout:* Kiểm tra lại `Data Source` trong `QL_XetNghiem/App.config` và đảm bảo dịch vụ `SQL Server` đang chạy trong `services.msc`.
   - *Lỗi đăng nhập Windows Authentication:* Đảm bảo tài khoản Windows hiện tại có quyền truy cập vào instance SQL Server và database `QL_XETNGHIEM`.

---

## G. Kiểm thử

Theo báo cáo nghiệm thu nội bộ (Giai đoạn 16–17):
- **Build:** `0 Errors, 0 Warnings` trên `.NET Framework 4.7.2`.
- **Kiểm thử:** `82/82` ca đã thực hiện đạt `PASS`, `0 FAIL` (gồm `R01–R07` kiểm thử tự động chỉ đọc & hồi quy, `W01–W04` CRUD tạm có dọn dẹp, `W05` luồng xuyên suốt E2E có backup/cleanup và `U01–U04` kiểm thử giao diện Desktop UI thực tế).
- **Hạng mục chưa hoàn thành:** Kiểm thử co giãn giao diện ở các mức DPI Windows khác (`U04.DPI`) hiện ở trạng thái `BLOCKED` (chưa thử trên thiết lập DPI khác 100%).

---

## H. Hạn chế

- Mật khẩu tài khoản mẫu được lưu và so sánh ở dạng rõ để phục vụ mục đích demo học tập; **không phù hợp để triển khai trực tiếp trong môi trường production** (cần nâng cấp sang hàm băm kèm salt).
- Một số nghiệp vụ mở rộng chưa triển khai theo phạm vi đồ án ban đầu, như chức năng hủy thanh toán/hoàn tiền hoặc chuyển thủ công trạng thái phiếu sang `Đã trả kết quả`.
- File `QL_XetNghiem/App.config` lưu cấu hình SQL Server cục bộ theo môi trường phát triển, cần điều chỉnh `Data Source` khi cài đặt trên máy khác.

---

## I. Tác giả

- **Tác giả:** `hoai khang` (`https://github.com/hoai-khang`)
