# Hướng dẫn chạy MCU-SV

## 1. Yêu cầu cài đặt

| Phần mềm | Ghi chú |
|---|---|
| .NET SDK 10 | https://dotnet.microsoft.com/download |
| SQL Server LocalDB | Có sẵn khi cài Visual Studio 2022 (workload "ASP.NET and web development"), hoặc cài SQL Server Express LocalDB |
| Node.js 20 trở lên | Chỉ cần khi muốn sửa hoặc build lại giao diện |

Kiểm tra LocalDB: mở cửa sổ lệnh và chạy `sqllocaldb info`, kết quả phải có `MSSQLLocalDB`.

## 2. Chạy nhanh (dùng giao diện đã build sẵn trong gói nộp bài)

```
cd src/McuSv.Api
dotnet run
```

Mở trình duyệt tại http://localhost:5181. Lần chạy đầu, chương trình tự tạo CSDL `McuSvDb` trên LocalDB
(áp dụng 4 migration) và nạp dữ liệu mẫu.

Nếu thư mục `src/McuSv.Api/wwwroot` chưa có (ví dụ khi lấy mã từ Git), build giao diện trước:

```
cd web
npm install
npm run build
```

Lệnh build ghi kết quả vào `src/McuSv.Api/wwwroot`.

Có thể mở `McuSv.sln` bằng Visual Studio 2022 (bản hỗ trợ .NET 10) rồi nhấn F5 với project `McuSv.Api`.

## 3. Tài khoản dùng thử

| Vai trò | Tên đăng nhập | Mật khẩu |
|---|---|---|
| Quản trị | `quantri` | `QuanTri@123` |
| Giáo viên (lớp L10A, L11A) | `gv.an` | `GiaoVien@123` |
| Giáo viên (lớp L12A, L12B) | `gv.binh` | `GiaoVien@123` |
| Học sinh (lớp L10A) | `hs0001` | `HocSinh@123` |
| Học sinh (lớp L12A) | `hs0027` | `HocSinh@123` |

Dữ liệu mẫu: 36 học sinh, 4 lớp (L12A đã đầy sĩ số để thử quy tắc ghi danh, L12B ở trạng thái Nháp),
điểm danh 6 tuần gần nhất. Tất cả là dữ liệu giả.

## 4. Chạy kiểm thử

```
dotnet test
```

Kiểm thử dùng SQLite trong bộ nhớ nên không cần LocalDB. Kết quả mong đợi: 80 ca đạt.

## 5. Phát triển giao diện

Chạy API ở cổng 5181 như mục 2, rồi trong thư mục `web`:

```
npm run dev
```

Mở http://localhost:5182. Vite chuyển tiếp các yêu cầu `/api` sang cổng 5181.

## 6. Làm lại CSDL từ đầu

```
dotnet tool restore
dotnet ef database drop -f -p src/McuSv.Infrastructure -s src/McuSv.Api
```

Lần chạy sau, chương trình tự tạo lại CSDL và dữ liệu mẫu.
