# Báo cáo kiểm thử hệ thống MCU-SV

- Người thực hiện: Thái Phúc Toàn (DT)
- Ngày thực hiện: 05/12/2026 (thứ Bảy), trên trình duyệt Edge với dữ liệu mẫu
- Căn cứ: các use case UC-01 đến UC-06 trong đặc tả yêu cầu

## 1. Kết quả các ca kiểm thử hệ thống

| Mã | UC | Bước thực hiện | Kết quả mong đợi | Kết quả |
|---|---|---|---|:-:|
| TC-HT-01 | UC-01 | Đăng nhập "quantri" với mật khẩu sai | Báo "Sai tên đăng nhập hoặc mật khẩu." | Đạt |
| TC-HT-02 | UC-01 | Đăng nhập đúng với vai trò quản trị | Vào Tổng quan, menu có 6 mục | Đạt |
| TC-HT-03 | UC-01 | Đăng nhập giáo viên, gọi API danh sách học sinh | Menu 4 mục; API trả 403 | Đạt |
| TC-HT-04 | UC-01 | Đăng nhập học sinh, gọi API danh sách lớp | Menu 1 mục; API trả 403 | Đạt |
| TC-HT-05 | UC-02 | Bấm Lưu khi form thêm học sinh để trống | Lỗi hiện dưới ô Họ tên và SĐT phụ huynh | Đạt |
| TC-HT-06 | UC-02 | Thêm học sinh hợp lệ, chọn tạo tài khoản | Sinh mã HS0037, báo tài khoản và mật khẩu tạm | Đạt |
| TC-HT-07 | UC-04 | Ghi danh thêm học sinh vào lớp L12A (8/8) | Báo "Lớp L12A đã đủ sĩ số (8/8)." | Đạt |
| TC-HT-08 | UC-05 | Mở điểm danh lớp L10A ngày thứ Bảy | Báo không có lịch học, khóa nút lưu | Đạt |
| TC-HT-09 | UC-05 | Sửa một học sinh từ Vắng sang Có mặt ở buổi 02/12, lưu | Dữ liệu trên máy chủ được cập nhật | Đạt |
| TC-HT-10 | UC-05 | Mở điểm danh trên màn hình rộng 390 px | Menu ở đáy, nút đủ lớn, không cuộn ngang | Đạt |
| TC-HT-11 | UC-06 | Báo cáo lớp L10A trong 30 ngày | Hiện số buổi, tỉ lệ chung, tỉ lệ từng em | Đạt |
| TC-HT-12 | UC-03 | Xem lớp ở trạng thái Nháp và Đang mở | Nút thao tác đúng với trạng thái | Đạt |
| TC-HT-13 | FR-HT-05 | Xem nhật ký sau khi đăng nhập | Có dòng "Đăng nhập" của quản trị | Đạt |
| TC-HT-14 | UC-04, 06 | Đăng nhập "hs0001", mở trang Tổng quan | Thấy lớp L10A, tỉ lệ có mặt và lịch sử điểm danh của mình | Đạt |

Tổng: 14/14 ca đạt.

## 2. Kiểm thử đơn vị (tự động, `dotnet test`)

| Lớp kiểm thử | Chức năng | Mã ca | Số ca chạy | Đạt |
|---|---|---|:-:|:-:|
| XacThucTests | Đăng nhập, băm mật khẩu, tạm khóa | TC-DN-01..10 | 13 | 13 |
| HocSinhTests | Hồ sơ học sinh, tìm kiếm, phân trang, xuất Excel | TC-HS-01..11 | 22 | 22 |
| LopHocTests | Lớp học, lịch học, trạng thái, phân quyền xem | TC-LH-01..09 | 12 | 12 |
| GhiDanhTests | Quy tắc ghi danh R1–R5, kết thúc, ghi danh lại | TC-GD-01..14 | 17 | 17 |
| DiemDanhTests | Quy tắc D1–D6, báo cáo, lịch sử, tổng quan | TC-DD-01..15 | 16 | 16 |
| **Tổng** | | 59 mã ca | **80** | **80 (100%)** |

## 3. Lỗi phát hiện và cách xử lý

| STT | Mô tả lỗi | Phát hiện ở | Mức độ | Cách xử lý |
|:-:|---|---|---|---|
| 1 | Nút đăng xuất dành cho điện thoại vẫn hiện trên máy tính do thứ tự quy tắc CSS | Kiểm thử increment 1 | Thấp | Tăng độ ưu tiên của bộ chọn CSS |
| 2 | Gói thư viện phụ thuộc gián tiếp có cảnh báo lỗ hổng bảo mật | Build increment 1 | Trung bình | Ghim phiên bản mới của gói |
| 3 | Ô nhập trong form chưa gắn nhãn, trình đọc màn hình không đọc được | Kiểm thử increment 2 | Trung bình | Gắn nhãn for/id cho mọi ô |
| 4 | Ô chọn thứ trong lịch học bị trùng id khi có nhiều ca | Rà soát mã increment 2 | Thấp | Dùng aria-label theo từng ca |
| 5 | Ca kiểm thử TC-DD-12 tính sai giá trị mong đợi (66,7% thay vì 55,6%) | Chạy kiểm thử increment 4 | Thấp (lỗi ca kiểm thử) | Tính lại bằng tay, sửa giá trị mong đợi |

## 4. Kết luận

Đạt tiêu chí kết thúc trong kế hoạch kiểm thử: 100% ca kiểm thử đơn vị đạt, 14/14 ca kiểm thử hệ thống đạt, 5 lỗi phát hiện đều đã xử lý, không còn lỗi nghiêm trọng.
