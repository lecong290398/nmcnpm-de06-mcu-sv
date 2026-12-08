# Kế hoạch kiểm thử MCU-SV

- Người lập: Thái Phúc Toàn (DT)
- Người rà soát: Nguyễn Hoàng Lê Công
- Căn cứ: Đặc tả yêu cầu (Chương 3), Thiết kế (Chương 4), Bài 5 – Kiểm thử phần mềm

## 1. Kế hoạch

| Mục | Nội dung |
|---|---|
| Phạm vi | 22 yêu cầu chức năng có đánh dấu MCU-SV; yêu cầu phi chức năng NFR-01 đến NFR-06 |
| Không thuộc phạm vi | Học phí, tra cứu phụ huynh, bài tập, kiểm tra; kiểm thử tải lớn, kiểm thử bảo mật chuyên sâu |
| Mô hình | Mô hình chữ V: mỗi pha thiết kế là căn cứ cho một mức kiểm thử; chạy lại toàn bộ kiểm thử đơn vị sau mỗi increment (kiểm thử hồi quy) |
| Chiến lược | Kiểm thử đơn vị và tích hợp tự động (xUnit, hộp đen trên service, SQLite trong bộ nhớ); kiểm thử hệ thống và chấp nhận thủ công trên trình duyệt theo use case |
| Môi trường | Windows 11; .NET 10; SQL Server LocalDB với dữ liệu mẫu; Edge ở độ rộng 1440 px và 390 px |
| Tiêu chí bắt đầu | Increment đã build được; tài liệu thiết kế của increment đã rà soát |
| Tiêu chí kết thúc | 100% ca kiểm thử đơn vị đạt; mọi ca kiểm thử hệ thống mức Cao đạt; không còn lỗi nghiêm trọng chưa sửa |
| Phân công | Toàn: lập kế hoạch, thiết kế ca, kiểm thử hệ thống, báo cáo. Công: viết kiểm thử đơn vị cho quy tắc ghi danh, sửa lỗi |
| Rủi ro | Dữ liệu mẫu phụ thuộc ngày chạy: dùng đồng hồ giả `IDongHo` trong kiểm thử đơn vị để kết quả ổn định |

## 2. Phân vùng tương đương và giá trị biên

| Dữ liệu | Vùng hợp lệ | Vùng không hợp lệ | Giá trị biên đã thử | Ca kiểm thử |
|---|---|---|---|---|
| Khối lớp của học sinh | 10 – 12 | < 10, > 12 | 9, 10, 11, 12, 13 | TC-HS-01 |
| Độ dài họ tên | 2 – 100 ký tự | 0 – 1, > 100 | 0, 1, 2, 100, 101 | TC-HS-02, 03 |
| SĐT phụ huynh | 10 chữ số, bắt đầu bằng 0 | Trống, 9 hoặc 11 số, không bắt đầu bằng 0, có chữ | 9, 10, 11 số | TC-HS-04 |
| Sĩ số tối đa của lớp | 1 – 100 | ≤ 0, > 100 | 0, 1, 100, 101 | TC-LH-01 |
| Số học sinh khi ghi danh (sĩ số 3) | 0 – 2 đang học | ≥ 3 đang học | học sinh thứ 3 và thứ 4 | TC-GD-07 |
| Số lần sai mật khẩu | < 5 | ≥ 5 | 4 và 5 lần | TC-DN-05, 06 |
| Tuổi buổi điểm danh (giáo viên) | 0 – 7 ngày | > 7 ngày, ngày tương lai | 7, 8 ngày; ngày mai | TC-DD-04, 06 |

## 3. Bảng quyết định cho quy tắc ghi danh

Điều kiện được kiểm tra theo thứ tự, điều kiện đầu tiên sai quyết định kết quả, nên chỉ cần 5 cột thay vì 2⁴ = 16 tổ hợp.

| Điều kiện, hành động | R1 | R2 | R3 | R4 | R5 |
|---|:-:|:-:|:-:|:-:|:-:|
| C1. Học sinh tồn tại, chưa xóa, đang học | Đ | S | Đ | Đ | Đ |
| C2. Lớp tồn tại và đang mở | Đ | – | S | Đ | Đ |
| C3. Học sinh chưa có trong lớp | Đ | – | – | S | Đ |
| C4. Số đang học < sĩ số tối đa | Đ | – | – | – | S |
| Lưu ghi danh "Đang học" | X | | | | |
| Báo lỗi về học sinh | | X | | | |
| Báo lỗi lớp không mở | | | X | | |
| Báo lỗi đã có trong lớp | | | | X | |
| Báo lỗi đủ sĩ số | | | | | X |
| Ca kiểm thử | TC-GD-01 | TC-GD-02, 03 | TC-GD-04 | TC-GD-05 | TC-GD-06, 07 |

## 4. Quy tắc điểm danh và ca kiểm thử

| Điều kiện | Quy tắc | Kết quả khi sai | Ca kiểm thử |
|---|---|---|---|
| D1. Quản trị, hoặc giáo viên phụ trách lớp | Phân quyền theo lớp | "Bạn không phụ trách lớp này." | TC-DD-02 |
| D2. Lớp đang mở | Lớp tạm dừng, đã đóng không điểm danh | Báo trạng thái lớp | TC-DD-03 |
| D3. Ngày không ở tương lai | Không điểm danh trước | "Không điểm danh cho ngày ở tương lai." | TC-DD-04 |
| D4. Ngày có lịch học | Đúng thứ trong lịch tuần | "Ngày này lớp không có lịch học." | TC-DD-05 |
| D5. Giáo viên: không cũ hơn 7 ngày | Quản trị không giới hạn | Đề nghị liên hệ quản trị | TC-DD-06, 07 |
| D6. Học sinh thuộc lớp vào ngày đó | Ghi danh trước hoặc đúng ngày | Báo mã học sinh không hợp lệ | TC-DD-08, 11 |

## 5. Chuyển đổi trạng thái của lớp

- Hợp lệ: Nháp → Đang mở, Đang mở → Đã đóng.
- Không hợp lệ: Đã đóng → Đang mở, xóa lớp đang mở.
- Ca kiểm thử: TC-LH-08, TC-LH-09, TC-GD-11 (đóng lớp thì ghi danh chuyển sang Hoàn thành).
