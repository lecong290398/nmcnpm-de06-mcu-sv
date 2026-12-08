# MCU-SV – Phần mềm quản lý học sinh

Bài tập lớn học phần **Nhập môn Công nghệ phần mềm (IT40)**, Trường Đại học Mở Hà Nội – Đề số 6.

Nhóm thực hiện: Nguyễn Hoàng Lê Công (24C1002H3644, RAI), Thái Phúc Toàn (24C1002H0970, DT).

MCU-SV hiện thực nhóm chức năng **hồ sơ học sinh – lớp học – ghi danh – điểm danh** của bài toán quản lý học sinh,
theo nghiệp vụ khảo sát tại Trung tâm luyện thi Vật Lý MCU edu. Đây là phần mềm do nhóm viết mới cho bài tập lớn,
không chứa mã nguồn hay dữ liệu của hệ thống đang vận hành tại trung tâm. Toàn bộ dữ liệu mẫu là dữ liệu giả.

## Chức năng

| Vai trò | Chức năng |
|---|---|
| Quản trị | Quản lý hồ sơ học sinh (thêm, sửa, tìm kiếm, phân trang, xóa mềm, xuất Excel), lớp học và lịch tuần, ghi danh, điểm danh mọi lớp, báo cáo chuyên cần, nhật ký thao tác |
| Giáo viên | Xem lớp mình phụ trách, điểm danh (trong vòng 7 ngày), báo cáo chuyên cần lớp mình |
| Học sinh | Xem lớp đang học, lịch học và lịch sử điểm danh của mình |

## Công nghệ và kiến trúc

- Backend: ASP.NET Core Minimal API (.NET 10), Entity Framework Core 10, SQL Server LocalDB.
- Frontend: Vue 3 + Vue Router, Vite; giao diện dùng được trên máy tính và điện thoại.
- Kiểm thử: xUnit, CSDL SQLite trong bộ nhớ.
- Kiến trúc phân lớp:

```
src/
  McuSv.Domain          Thực thể nghiệp vụ (HocSinh, LopHoc, LichHoc, GhiDanh, DiemDanh, NguoiDung, NhatKy)
  McuSv.Application     Quy tắc nghiệp vụ (các *Service), giao diện ISvDb
  McuSv.Infrastructure  EF Core DbContext, migration, dữ liệu mẫu
  McuSv.Api             Endpoint HTTP, xác thực cookie, phân quyền; phục vụ giao diện đã build trong wwwroot
web/                    Giao diện Vue 3
tests/McuSv.Tests       Kiểm thử đơn vị (80 ca)
```

## Lịch sử phát triển theo mô hình tăng trưởng

| Increment | Nội dung | Migration |
|---|---|---|
| 1 | Khung dự án, CSDL, đăng nhập, phân quyền, nhật ký | `Inc1_KhoiTao` |
| 2 | Hồ sơ học sinh, lớp học, lịch học | `Inc2_HocSinhLopHoc` |
| 3 | Ghi danh học sinh vào lớp | `Inc3_GhiDanh` |
| 4 | Điểm danh, báo cáo chuyên cần, tổng quan | `Inc4_DiemDanh` |

Xem chi tiết bằng `git log`.

## Tài liệu

- [HUONG_DAN_CHAY.md](HUONG_DAN_CHAY.md): cài đặt, chạy và tài khoản dùng thử.
- [docs/quy-trinh-lam-viec.md](docs/quy-trinh-lam-viec.md): quy trình nhánh, commit, Pull Request và rà soát của nhóm.
- [docs/nhan-xet-toan.md](docs/nhan-xet-toan.md): nhận xét và kết quả kiểm tra lại của Thái Phúc Toàn.

Cách chạy và tài khoản dùng thử: xem [HUONG_DAN_CHAY.md](HUONG_DAN_CHAY.md).
