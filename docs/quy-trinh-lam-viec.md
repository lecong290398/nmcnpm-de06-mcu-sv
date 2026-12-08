# Quy trình làm việc với Git của nhóm

Áp dụng từ ngày 08/12/2026 cho mọi thay đổi trên kho MCU-SV.

## 1. Nhánh

- `main`: luôn build được và chạy kiểm thử đạt. Không đẩy thẳng vào `main`.
- Mỗi thay đổi làm trên một nhánh riêng, đặt tên theo loại việc:

| Tiền tố | Dùng cho | Ví dụ |
|---|---|---|
| `feat/` | Chức năng mới | `feat/diem-danh-qr` |
| `fix/` | Sửa lỗi | `fix/si-so-lop` |
| `docs/` | Tài liệu | `docs/quy-trinh` |
| `test/` | Bổ sung kiểm thử | `test/bao-cao-chuyen-can` |

## 2. Commit

- Mỗi commit làm một việc, viết bằng tiếng Việt, dòng đầu không quá 72 ký tự.
- Dòng đầu nói việc đã làm; các dòng sau (nếu cần) nói lý do và phạm vi.
- Chạy `dotnet test` trước khi commit thay đổi mã nguồn.

## 3. Pull Request và rà soát

1. Đẩy nhánh lên GitHub, mở Pull Request vào `main`.
2. Mô tả: làm gì, vì sao, đã kiểm thử thế nào.
3. Thành viên còn lại rà soát theo danh sách bên dưới, ghi nhận xét, chọn **Approve** hoặc **Request changes**.
4. Người rà soát gộp (merge) sau khi đã Approve. Tác giả không tự gộp Pull Request của mình.

Danh sách rà soát:

- [ ] Đúng yêu cầu (FR, quy tắc R1–R5, D1–D6) đã ghi trong đặc tả.
- [ ] Build không lỗi, `dotnet test` đạt toàn bộ.
- [ ] Có ca kiểm thử cho quy tắc mới hoặc lỗi vừa sửa.
- [ ] Đặt tên đúng quy ước, không có mã thừa.
- [ ] Không có mật khẩu, khóa bí mật hay dữ liệu thật.

## 4. Phân công rà soát

| Tác giả | Người rà soát |
|---|---|
| Nguyễn Hoàng Lê Công | Thái Phúc Toàn |
| Thái Phúc Toàn | Nguyễn Hoàng Lê Công |
