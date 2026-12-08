# Biên bản rà soát kỹ thuật

Hai buổi rà soát theo Bài 6 – Đảm bảo chất lượng phần mềm: gửi tài liệu và danh sách kiểm tra trước buổi họp; trong buổi họp chỉ ghi nhận vấn đề, không bàn cách sửa; sau buổi họp tác giả sửa, chủ tọa kiểm tra lại và áp dụng quy tắc 5%.

## 1. Inspection – Đặc tả yêu cầu phần mềm (SRS)

| Mục | Nội dung |
|---|---|
| Sản phẩm rà soát | Đặc tả yêu cầu phần mềm, phiên bản 1.0 |
| Hình thức | Inspection (thẩm định chính thức), họp trực tuyến qua Google Meet |
| Vai trò | Chủ tọa kiêm người đọc: Thái Phúc Toàn. Tác giả kiêm thư ký: Nguyễn Hoàng Lê Công |
| Thời gian | Gửi SRS và danh sách kiểm tra: 20:00 ngày 30/11/2026. Họp: 20:00 – 21:20, thứ Tư 02/12/2026. Kiểm tra lại sau sửa: 03/12/2026 |
| Danh sách kiểm tra | 8 tiêu chí IEEE 830 |
| Kết luận | Chấp nhận có sửa đổi nhỏ |
| Sau rà soát | Tác giả sửa 7 vấn đề; chủ tọa kiểm tra lại. Phần sửa dưới 5% nội dung SRS nên không phải họp lại |

Vấn đề phát hiện:

| STT | Vấn đề | Tiêu chí | Cách xử lý |
|:-:|---|---|---|
| 1 | "Lớp đầy thì không nhận thêm học sinh" chưa nói rõ thế nào là đầy, có tính học sinh đã nghỉ hay không | Không mơ hồ | Số ghi danh "Đang học" phải nhỏ hơn sĩ số tối đa (R5) |
| 2 | "Điểm danh nhanh" không đo được | Xác minh được | Đổi thành NFR-04: điểm danh một lớp không quá 4 thao tác |
| 3 | Giáo viên sửa điểm danh không giới hạn thời gian, mâu thuẫn với yêu cầu số liệu chuyên cần ổn định | Nhất quán | Thêm D5: giáo viên chỉ sửa trong 7 ngày, quản trị không giới hạn |
| 4 | Chưa có trường hợp học sinh nghỉ rồi quay lại học cùng lớp | Đầy đủ | Cho phép ghi danh lại, giữ bản ghi cũ làm lịch sử |
| 5 | Chưa quy định học sinh ghi danh giữa chừng có xuất hiện ở các buổi trước không | Đầy đủ | Buổi học chỉ gồm học sinh ghi danh trước hoặc đúng ngày đó |
| 6 | Xóa học sinh chưa rõ xóa hẳn hay giữ dữ liệu | Chính xác | Xóa mềm, khóa tài khoản, kết thúc ghi danh (FR-HS-04) |
| 7 | Một số FR chưa có độ ưu tiên | Có thứ tự | Gán Cao hoặc Trung bình cho toàn bộ 47 FR |

## 2. Walkthrough – Tài liệu thiết kế

| Mục | Nội dung |
|---|---|
| Sản phẩm rà soát | Tài liệu thiết kế, phiên bản 1.0: kiến trúc, ERD, sơ đồ lớp, tuần tự, trạng thái, API |
| Hình thức | Walkthrough qua Google Meet: tác giả chia sẻ màn hình, trình bày từng sơ đồ để thu thập góp ý |
| Vai trò | Tác giả trình bày: Thái Phúc Toàn. Người góp ý kiêm thư ký: Nguyễn Hoàng Lê Công |
| Thời gian | Gửi tài liệu: 20:00 ngày 02/12/2026. Họp: 20:30 – 21:15, thứ Năm 03/12/2026 |
| Kết luận | Chấp nhận có sửa đổi nhỏ; 5 góp ý đã đưa vào thiết kế |

Góp ý ghi nhận:

1. Tầng nghiệp vụ không gọi thẳng DbContext; tách giao diện `ISvDb` để kiểm thử thay được CSDL.
2. Thời gian hiện tại lấy qua `IDongHo`, nếu không sẽ không thử được giới hạn 7 ngày.
3. Chống ghi danh trùng cần chốt chặn ở CSDL (chỉ mục duy nhất có điều kiện), không chỉ kiểm tra trong mã.
4. Lớp "Tạm dừng" không được nhận điểm danh, cần ghi rõ trên sơ đồ trạng thái.
5. Bảng `NhatKy` không có khóa ngoại tới `NguoiDung` để giữ lịch sử.
