using McuSv.Application.XacThuc;
using McuSv.Domain;
using Microsoft.EntityFrameworkCore;

namespace McuSv.Infrastructure.DuLieu;

/// <summary>
/// Nạp dữ liệu mẫu khi CSDL còn trống. Toàn bộ là dữ liệu giả:
/// họ tên ghép ngẫu nhiên, trường học không có thật, số điện thoại dạng 0900xxxxxx.
/// </summary>
public static class DuLieuMau
{
    public static async Task NapAsync(SvDbContext db)
    {
        await NapTaiKhoanAsync(db);
        await NapHocSinhLopAsync(db);
        await NapGhiDanhAsync(db);
        await NapDiemDanhAsync(db);
    }

    /// <summary>Điểm danh mẫu cho các buổi học trong 6 tuần trước (không gồm hôm nay), vắng ngẫu nhiên khoảng 8%.</summary>
    private static async Task NapDiemDanhAsync(SvDbContext db)
    {
        if (await db.DiemDanhs.AnyAsync()) return;
        var rd = new Random(12);
        var homNay = DateOnly.FromDateTime(DateTime.Today);
        var lops = await db.LopHocs.Include(l => l.LichHocs).Where(l => l.TrangThai == TrangThaiLop.DangMo).ToListAsync();
        foreach (var lop in lops)
        {
            var hss = await db.GhiDanhs.Where(g => g.LopHocId == lop.Id && g.TrangThai == TrangThaiGhiDanh.DangHoc).Select(g => g.HocSinhId).ToListAsync();
            for (var ngay = homNay.AddDays(-42); ngay < homNay; ngay = ngay.AddDays(1))
            {
                if (lop.LichHocs.All(c => c.Thu != LichHoc.ThuCua(ngay))) continue;
                foreach (var hs in hss)
                {
                    var vang = rd.NextDouble() < (hs % 7 == 0 ? 0.3 : 0.06);   // vài học sinh hay vắng hơn để báo cáo có ý nghĩa
                    db.DiemDanhs.Add(new DiemDanh { LopHocId = lop.Id, HocSinhId = hs, Ngay = ngay, CoMat = !vang,
                        GhiChu = vang && rd.Next(3) == 0 ? "Phụ huynh xin phép" : "", NguoiDiemDanhId = lop.GiaoVienId,
                        ThoiGianCapNhat = ngay.ToDateTime(new TimeOnly(19, 0)) });
                }
            }
        }
        await db.SaveChangesAsync();
    }

    /// <summary>Xếp học sinh mẫu vào lớp đúng khối. Lớp L12A được xếp đầy để thử quy tắc sĩ số.</summary>
    private static async Task NapGhiDanhAsync(SvDbContext db)
    {
        if (await db.GhiDanhs.AnyAsync()) return;
        var batDau = DateOnly.FromDateTime(DateTime.Today).AddDays(-60);
        var lops = await db.LopHocs.Where(l => l.TrangThai == TrangThaiLop.DangMo).ToListAsync();
        foreach (var lop in lops)
        {
            var soLuong = lop.MaLop switch { "L10A" => 12, "L11A" => 10, _ => lop.SiSoToiDa };
            var hss = await db.HocSinhs.Where(h => h.Khoi == lop.Khoi && h.TrangThai == TrangThaiHocSinh.DangHoc && !h.DaXoa)
                                       .OrderBy(h => h.MaHocSinh).Take(soLuong).ToListAsync();
            foreach (var h in hss)
                db.GhiDanhs.Add(new GhiDanh { HocSinhId = h.Id, LopHocId = lop.Id, NgayGhiDanh = batDau, TrangThai = TrangThaiGhiDanh.DangHoc });
        }
        await db.SaveChangesAsync();
    }

    private static async Task NapTaiKhoanAsync(SvDbContext db)
    {
        if (await db.NguoiDungs.AnyAsync()) return;
        var bayGio = DateTime.Now;
        db.NguoiDungs.AddRange(
            new NguoiDung { TenDangNhap = "quantri", HoTen = "Quản trị viên", VaiTro = VaiTro.QuanTri, MatKhauHash = BamMatKhau.Bam("QuanTri@123"), NgayTao = bayGio },
            new NguoiDung { TenDangNhap = "gv.an", HoTen = "Trần Văn An", VaiTro = VaiTro.GiaoVien, MatKhauHash = BamMatKhau.Bam("GiaoVien@123"), NgayTao = bayGio },
            new NguoiDung { TenDangNhap = "gv.binh", HoTen = "Lê Thị Bình", VaiTro = VaiTro.GiaoVien, MatKhauHash = BamMatKhau.Bam("GiaoVien@123"), NgayTao = bayGio });
        await db.SaveChangesAsync();
    }

    private static readonly string[] Ho = ["Nguyễn", "Trần", "Lê", "Phạm", "Hoàng", "Vũ", "Đặng", "Bùi", "Đỗ", "Ngô", "Dương", "Lý"];
    private static readonly string[] Dem = ["Minh", "Gia", "Ngọc", "Thanh", "Đức", "Bảo", "Khánh", "Hoài", "Quốc", "Thu"];
    private static readonly string[] Ten = ["Anh", "Khoa", "Hân", "Long", "Vy", "Phúc", "Trâm", "Nam", "My", "Huy", "Linh", "Tú", "Quân", "Ngân", "Duy", "Thảo", "Kiệt", "Nhi"];
    private static readonly string[] Truong = ["THPT Hoa Sen", "THPT Bình Minh", "THPT Ánh Dương", "THPT Sông Xanh"];

    private static async Task NapHocSinhLopAsync(SvDbContext db)
    {
        if (await db.HocSinhs.AnyAsync()) return;
        var bayGio = DateTime.Now;
        var rd = new Random(2026);

        for (var i = 1; i <= 36; i++)
        {
            var khoi = i <= 14 ? 10 : i <= 26 ? 11 : 12;
            var ho = Ho[rd.Next(Ho.Length)];
            db.HocSinhs.Add(new HocSinh
            {
                MaHocSinh = $"HS{i:D4}",
                HoTen = $"{ho} {Dem[rd.Next(Dem.Length)]} {Ten[rd.Next(Ten.Length)]}",
                NgaySinh = new DateOnly(2026 - khoi - 6, rd.Next(1, 13), rd.Next(1, 28)),
                GioiTinh = rd.Next(2) == 0 ? "Nam" : "Nữ",
                SoDienThoai = i % 3 == 0 ? "" : $"0900{i:D6}",
                TenPhuHuynh = $"{ho} {(rd.Next(2) == 0 ? "Văn" : "Thị")} {Ten[rd.Next(Ten.Length)]}",
                SdtPhuHuynh = $"0911{i:D6}",
                TruongHoc = Truong[rd.Next(Truong.Length)],
                Khoi = khoi,
                TrangThai = i == 13 ? TrangThaiHocSinh.BaoLuu : TrangThaiHocSinh.DangHoc,
                NgayTao = bayGio
            });
        }
        await db.SaveChangesAsync();

        var gvAn = await db.NguoiDungs.FirstAsync(n => n.TenDangNhap == "gv.an");
        var gvBinh = await db.NguoiDungs.FirstAsync(n => n.TenDangNhap == "gv.binh");
        TimeOnly G(int h, int m) => new(h, m);
        db.LopHocs.AddRange(
            new LopHoc { MaLop = "L10A", TenLop = "Vật lí 10 – Nền tảng", Khoi = 10, GiaoVienId = gvAn.Id, SiSoToiDa = 20, TrangThai = TrangThaiLop.DangMo, NgayTao = bayGio,
                LichHocs = [new() { Thu = 2, GioBatDau = G(17, 0), GioKetThuc = G(18, 30) }, new() { Thu = 4, GioBatDau = G(17, 0), GioKetThuc = G(18, 30) }] },
            new LopHoc { MaLop = "L11A", TenLop = "Vật lí 11 – Trọng tâm", Khoi = 11, GiaoVienId = gvAn.Id, SiSoToiDa = 15, TrangThai = TrangThaiLop.DangMo, NgayTao = bayGio,
                LichHocs = [new() { Thu = 3, GioBatDau = G(18, 45), GioKetThuc = G(20, 15) }, new() { Thu = 5, GioBatDau = G(18, 45), GioKetThuc = G(20, 15) }] },
            new LopHoc { MaLop = "L12A", TenLop = "Vật lí 12 – Luyện đề", Khoi = 12, GiaoVienId = gvBinh.Id, SiSoToiDa = 8, TrangThai = TrangThaiLop.DangMo, NgayTao = bayGio,
                LichHocs = [new() { Thu = 3, GioBatDau = G(17, 0), GioKetThuc = G(18, 30) }, new() { Thu = 6, GioBatDau = G(17, 0), GioKetThuc = G(18, 30) }] },
            new LopHoc { MaLop = "L12B", TenLop = "Vật lí 12 – Ôn thi cấp tốc", Khoi = 12, GiaoVienId = gvBinh.Id, SiSoToiDa = 12, TrangThai = TrangThaiLop.Nhap, NgayTao = bayGio,
                LichHocs = [new() { Thu = 7, GioBatDau = G(8, 0), GioKetThuc = G(10, 0) }] });

        // Tài khoản cho hai học sinh đầu tiên để thử vai trò Học sinh
        foreach (var ma in new[] { "HS0001", "HS0027" })
        {
            var h = await db.HocSinhs.FirstAsync(x => x.MaHocSinh == ma);
            db.NguoiDungs.Add(new NguoiDung { TenDangNhap = ma.ToLowerInvariant(), HoTen = h.HoTen, VaiTro = VaiTro.HocSinh, MatKhauHash = BamMatKhau.Bam("HocSinh@123"), HocSinhId = h.Id, NgayTao = bayGio });
        }
        await db.SaveChangesAsync();
    }
}
