# Nhận xét và kiểm tra lại – Thái Phúc Toàn

- Mã sinh viên: 24C1002H0970
- Vai trò: Thiết kế, kiểm thử (DT)
- Ngày viết: 08/12/2026

## 1. Phần tôi phụ trách

- Chủ tọa buổi Inspection đặc tả yêu cầu (SRS) ngày 02/12/2026.
- Trình bày tài liệu thiết kế trong buổi Walkthrough ngày 03/12/2026.
- Increment 4: thiết kế màn hình điểm danh, báo cáo chuyên cần và viết ca kiểm thử TC-DD (phần lập trình do Công tích hợp).
- Lập trình: thêm ô lọc "Chỉ hiện học sinh dưới 75%" trên màn hình Báo cáo chuyên cần (web/src/views/BaoCao.vue).


## 2. Kiểm tra lại trên máy của tôi

- Lấy mã nguồn mới nhất từ kho GitHub của nhóm.
- Chạy `dotnet test`: 80/80 ca kiểm thử đạt.
- Đọc lại Chương 4 (thiết kế) và Chương 5 (cài đặt, kiểm thử) để chuẩn bị vấn đáp.

## 3. Vấn đề đã phát hiện

Buổi Inspection SRS (02/12) phát hiện 7 vấn đề, tác giả đã sửa hết, tôi kiểm tra lại ngày 03/12. Ví dụ:

- "Lớp đầy" chưa rõ có tính học sinh đã nghỉ không → chỉ tính học sinh đang học.
- "Điểm danh nhanh" không đo được → đổi thành điểm danh một lớp không quá 4 thao tác (NFR-04).
- Giáo viên sửa điểm danh không giới hạn → thêm quy tắc D5: chỉ sửa trong 7 ngày.

Khi kiểm thử Increment 4, ca TC-DD-12 tính sai giá trị mong đợi (66,7% thay vì 55,6%). Đây là lỗi của ca kiểm thử, không phải lỗi chương trình; đã tính lại bằng tay và sửa.

## 4. Đề xuất cải tiến

- Học sinh tự điểm danh bằng mã QR của buổi học.
- Gửi thông báo vắng học cho phụ huynh.
- Thêm kiểm thử giao diện tự động cho màn hình điểm danh.
