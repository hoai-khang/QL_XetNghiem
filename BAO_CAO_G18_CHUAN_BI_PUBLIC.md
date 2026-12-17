# BÁO CÁO GIAI ĐOẠN 18 – CHUẨN BỊ REPOSITORY PUBLIC

**Dự án:** `QL_XetNghiem`  
**Repository:** `https://github.com/hoai-khang/QL_XetNghiem` (hiện vẫn **Private**)  
**Ngày thực hiện:** 2026-12-17

---

## 1. Mục tiêu Giai đoạn 18

Chuẩn bị repository GitHub sạch sẽ, có `README.md` tiếng Việt đầy đủ, loại bỏ thông tin máy cá nhân và mật khẩu demo khỏi các tài liệu đang được Git theo dõi, đồng thời bảo toàn nguyên vẹn mã nguồn, cấu hình chạy và dữ liệu nghiệm thu G17 (chưa commit, chưa push, chưa đổi Public).

---

## 2. Commit G17 trước khi chỉnh sửa

- **Branch:** `master` (`origin/master`)
- **Commit Hash:** `6cf1d9169ef230da56649f3259de1c68f96820c9` (`6cf1d91`)
- **Commit Message:** `Final: Hoan tat ung dung QL_XetNghiem - G17 acceptance`
- **Sao lưu trước khi sửa:** Đã sao lưu bản gốc của 3 file báo cáo G16–G17 trước khi chỉnh sửa.

---

## 3. Danh sách file đã tạo mới

1. `README.md` — Tài liệu giới thiệu dự án, công nghệ, 12 chức năng chính, phân quyền 3 vai trò, yêu cầu hệ thống, hướng dẫn cài đặt từng bước (có hướng dẫn sử dụng `QL_XetNghiem/App.config.example`), kết quả kiểm thử G17 (`82/82 PASS`, lưu ý `U04.DPI` chưa thử ở mức DPI khác), hạn chế và tác giả (`hoai khang`), **không** chứa mật khẩu, token hoặc đường dẫn cá nhân.
2. `QL_XetNghiem/App.config.example` — File cấu hình mẫu dùng `Data Source=localhost` và Windows Authentication (`Integrated Security=True;`), giúp người clone dễ cấu hình SQL Server trên máy khác mà không sửa `App.config` hiện tại.
3. `BAO_CAO_G18_CHUAN_BI_PUBLIC.md` — Báo cáo tổng hợp Giai đoạn 18 (file hiện tại).

---

## 4. Danh sách file đã sửa

Chỉ chỉnh sửa **3 file tài liệu** đã được Git theo dõi để ẩn thông tin cá nhân/demo, **giữ nguyên** toàn bộ số liệu, kết quả kỹ thuật và kết luận G17:
1. `BAO_CAO_KIEM_THU_GIAI_DOAN_16.md`
2. `BAO_CAO_NGHIEM_THU_UI_GIAI_DOAN_16.md`
3. `BIEN_BAN_NGHIEM_THU_TONG_THE.md`

---

## 5. Nội dung bảo mật đã xử lý

Trong 3 file tài liệu trên và `README.md`:
- Đường dẫn ổ đĩa cá nhân và đường dẫn backup SQL Server → thay bằng đường dẫn tương đối trong repo hoặc mô tả chung `<Thư mục Backup mặc định của SQL Server>`.
- Đường dẫn chứa username Windows cục bộ → thay bằng `<Thư mục lưu ảnh chụp nghiệm thu UI cục bộ>`.
- Tên máy SQL Server cá nhân trong các file báo cáo → thay bằng `<SQL Server cục bộ>`.
- Mật khẩu mẫu demo trong các báo cáo → thay bằng `[Đã ẩn thông tin đăng nhập demo]`.
- Kiểm tra quét lại cả 4 file (`README.md` + 3 file báo cáo): **0** kết quả khớp các chuỗi cá nhân/mật khẩu demo.

---

## 6. Kết quả build

- **Lệnh:** `MSBuild QL_XetNghiem.sln /t:Rebuild /p:Configuration=Debug /v:minimal /nologo`
- **Kết quả:** **Thành công** (`BUILD EXITCODE = 0`, **0 Errors, 0 Warnings**).

---

## 7. Kết quả so sánh source code & database với mốc G17

- **`git diff 6cf1d91 -- QL_XetNghiem/ Database/ QL_XetNghiem.sln`:** **0 dòng thay đổi** (toàn bộ `.cs`, `.Designer.cs`, `.resx`, `.csproj`, `.sln`, `App.config` và `Database/QL_XETNGHIEM.sql` giữ nguyên 100% so với commit G17).
- **Database `QL_XETNGHIEM` (9 bảng):** Khớp nguyên vẹn baseline (`BenhNhan: 10`, `ChiTietPhieuXetNghiem: 4`, `HoaDon: 2`, `KetQuaXetNghiem: 3`, `LoaiXetNghiem: 8`, `MauXetNghiem: 2`, `NhanVien: 5`, `PhieuXetNghiem: 3`, `TaiKhoan: 3`).

---

## 8. Các rủi ro & đề xuất cấu hình còn tồn tại

1. **`QL_XetNghiem/App.config` (giữ nguyên để bảo vệ G17):** Vẫn giữ cấu hình SQL Server cục bộ để ứng dụng chạy ổn định tại máy phát triển; đã bổ sung `QL_XetNghiem/App.config.example` (dùng `localhost`) và hướng dẫn trong `README.md` để người clone về máy khác dễ cập nhật `Data Source`.
2. **`Database/QL_XETNGHIEM.sql` & `TaiKhoanDAL.cs`:** Vẫn giữ dữ liệu tài khoản mẫu và cơ chế mật khẩu demo theo nguyên tắc bảo vệ G17; `README.md` đã ghi rõ cảnh báo không dùng cho môi trường production.
3. **Lịch sử commit `6cf1d91`:** Vì giữ nguyên commit G17, các phiên bản trước khi ẩn của 3 file báo cáo vẫn tồn tại trong commit `6cf1d91` nếu xem lịch sử Git (chỉ chứa tên máy cục bộ/đường dẫn/mật khẩu demo giả, không có secret thật).
4. **Các file báo cáo nội bộ chưa track:** `BAO_CAO_DUA_DU_AN_LEN_GITHUB.md`, `BAO_CAO_RA_SOAT_BAO_MAT_GITHUB.md` và `BAO_CAO_G18_CHUAN_BI_PUBLIC.md` hiện nằm ở local (trong đó 2 file trước có nhắc đường dẫn/tên máy cục bộ từ các bước kiểm tra trước); khuyến nghị chỉ stage/commit `README.md` và 3 file báo cáo G16–G17 đã xử lý sạch (hoặc dọn thêm nếu muốn đưa cả các báo cáo G18 lên).

---

## 9. Trạng thái sẵn sàng công khai

- **Trạng thái hiện tại:** Đã hoàn tất chuẩn bị trên local (`README.md` + 3 tài liệu nghiệm thu đã ẩn thông tin cá nhân + Build `0 Errors, 0 Warnings` + source code nguyên vẹn mốc G17).
- **Chưa thực hiện:** Chưa `git commit`, chưa `git push` và chưa chuyển repository sang **Public**.

---

## 10. Các bước tiếp theo chờ chủ sở hữu phê duyệt

1. Xem xét nội dung `README.md` và diff của 3 file báo cáo đã chỉnh sửa.
2. Xác nhận phạm vi file sẽ commit cho G18 (khuyến nghị: `README.md`, `BAO_CAO_KIEM_THU_GIAI_DOAN_16.md`, `BAO_CAO_NGHIEM_THU_UI_GIAI_DOAN_16.md`, `BIEN_BAN_NGHIEM_THU_TONG_THE.md`; quyết định có đưa thêm các báo cáo quá trình hay giữ local).
3. Cho phép tôi thực hiện commit + push G18 lên `origin/master`.
4. Sau khi xác minh trên GitHub xong, bạn tự thực hiện chuyển trạng thái **Private → Public** trong **Settings → Danger Zone → Change repository visibility** trên GitHub.
