using System.Text;
using System.Text.RegularExpressions;
using McuSv.Application.Chung;
using McuSv.Application.XacThuc;
using McuSv.Domain;
using Microsoft.EntityFrameworkCore;

namespace McuSv.Application.HocSinhs;

public record HocSinhInput(
    string? HoTen, DateOnly? NgaySinh, string? GioiTinh, string? SoDienThoai,
    string? TenPhuHuynh, string? SdtPhuHuynh, string? TruongHoc, int Khoi,
    TrangThaiHocSinh TrangThai = TrangThaiHocSinh.DangHoc, bool TaoTaiKhoan = false);

public record HocSinhDong(
    int Id, string MaHocSinh, string HoTen, DateOnly? NgaySinh, string GioiTinh, string SoDienThoai,
    string TenPhuHuynh, string SdtPhuHuynh, string TruongHoc, int Khoi, TrangThaiHocSinh TrangThai, bool CoTaiKhoan);

public record TaoHocSinhKetQua(HocSinhDong HocSinh, string? TenDangNhap, string? MatKhauTam);

public partial class HocSinhService(ISvDb db, IDongHo dongHo, NhatKyService nhatKy)
{
    public const int KhoiNhoNhat = 10, KhoiLonNhat = 12;
    public const string MatKhauMacDinh = "HocSinh@123";

    [GeneratedRegex(@"^0\d{9}$")]
    private static partial Regex MauSoDienThoai();

    /// <summary>
    /// Kiểm tra dữ liệu hồ sơ. Trả về null nếu hợp lệ, ngược lại trả về thông báo lỗi đầu tiên.
    /// Quy tắc: họ tên 2–100 ký tự; khối 10–12; SĐT phụ huynh bắt buộc;
    /// SĐT gồm 10 chữ số bắt đầu bằng 0; ngày sinh không ở tương lai.
    /// </summary>
    public string? KiemTra(HocSinhInput x)
    {
        var hoTen = x.HoTen?.Trim() ?? "";
        if (hoTen.Length < 2) return "Họ tên học sinh phải có ít nhất 2 ký tự.";
        if (hoTen.Length > 100) return "Họ tên học sinh không quá 100 ký tự.";
        if (x.Khoi < KhoiNhoNhat || x.Khoi > KhoiLonNhat) return "Khối lớp phải từ 10 đến 12.";
        if (string.IsNullOrWhiteSpace(x.SdtPhuHuynh)) return "Vui lòng nhập số điện thoại phụ huynh.";
        if (!MauSoDienThoai().IsMatch(x.SdtPhuHuynh.Trim())) return "Số điện thoại phụ huynh phải gồm 10 chữ số, bắt đầu bằng 0.";
        if (!string.IsNullOrWhiteSpace(x.SoDienThoai) && !MauSoDienThoai().IsMatch(x.SoDienThoai.Trim()))
            return "Số điện thoại học sinh phải gồm 10 chữ số, bắt đầu bằng 0.";
        if (x.NgaySinh is { } ns && ns > dongHo.HomNay) return "Ngày sinh không được ở tương lai.";
        if (x.GioiTinh is { Length: > 0 } gt && gt != "Nam" && gt != "Nữ") return "Giới tính chỉ nhận Nam hoặc Nữ.";
        return null;
    }

    public async Task<PhanTrang<HocSinhDong>> DanhSachAsync(string? tuKhoa, int? khoi, TrangThaiHocSinh? trangThai, int trang = 1, int soDong = 10)
    {
        trang = Math.Max(1, trang);
        soDong = Math.Clamp(soDong, 5, 100);
        var q = db.HocSinhs.AsNoTracking().Where(x => !x.DaXoa);
        if (!string.IsNullOrWhiteSpace(tuKhoa))
        {
            var k = tuKhoa.Trim();
            q = q.Where(x => x.HoTen.Contains(k) || x.MaHocSinh.Contains(k) || x.SdtPhuHuynh.Contains(k));
        }
        if (khoi is { } kh) q = q.Where(x => x.Khoi == kh);
        if (trangThai is { } tt) q = q.Where(x => x.TrangThai == tt);

        var tong = await q.CountAsync();
        var trangDuLieu = await q.OrderBy(x => x.MaHocSinh).Skip((trang - 1) * soDong).Take(soDong).ToListAsync();
        var ids = trangDuLieu.Select(x => x.Id).ToList();
        var coTk = await db.NguoiDungs.Where(n => n.HocSinhId != null && ids.Contains(n.HocSinhId.Value)).Select(n => n.HocSinhId!.Value).ToListAsync();
        return new PhanTrang<HocSinhDong>(trangDuLieu.Select(x => Dong(x, coTk.Contains(x.Id))).ToList(), trang, soDong, tong);
    }

    public async Task<HocSinhDong?> ChiTietAsync(int id)
    {
        var x = await db.HocSinhs.AsNoTracking().FirstOrDefaultAsync(h => h.Id == id && !h.DaXoa);
        if (x is null) return null;
        return Dong(x, await db.NguoiDungs.AnyAsync(n => n.HocSinhId == id));
    }

    public async Task<KetQua<TaoHocSinhKetQua>> ThemAsync(HocSinhInput input, NguoiDungHienTai nd)
    {
        if (KiemTra(input) is { } loi) return KetQua<TaoHocSinhKetQua>.That(loi);

        var hs = new HocSinh { NgayTao = dongHo.BayGio };
        GanDuLieu(hs, input);
        hs.MaHocSinh = await SinhMaAsync();
        db.HocSinhs.Add(hs);
        await db.SaveChangesAsync();

        string? tenDangNhap = null, matKhau = null;
        if (input.TaoTaiKhoan)
        {
            tenDangNhap = hs.MaHocSinh.ToLowerInvariant();
            matKhau = MatKhauMacDinh;
            db.NguoiDungs.Add(new NguoiDung
            {
                TenDangNhap = tenDangNhap, HoTen = hs.HoTen, VaiTro = VaiTro.HocSinh,
                MatKhauHash = BamMatKhau.Bam(matKhau), HocSinhId = hs.Id, NgayTao = dongHo.BayGio
            });
        }
        nhatKy.Ghi(nd, "Thêm", "Học sinh", $"{hs.MaHocSinh} – {hs.HoTen}");
        await db.SaveChangesAsync();
        return KetQua<TaoHocSinhKetQua>.Ok(new TaoHocSinhKetQua(Dong(hs, input.TaoTaiKhoan), tenDangNhap, matKhau));
    }

    public async Task<KetQua<HocSinhDong>> SuaAsync(int id, HocSinhInput input, NguoiDungHienTai nd)
    {
        var hs = await db.HocSinhs.FirstOrDefaultAsync(x => x.Id == id && !x.DaXoa);
        if (hs is null) return KetQua<HocSinhDong>.That("Không tìm thấy học sinh.");
        if (KiemTra(input) is { } loi) return KetQua<HocSinhDong>.That(loi);

        GanDuLieu(hs, input);
        nhatKy.Ghi(nd, "Sửa", "Học sinh", $"{hs.MaHocSinh} – {hs.HoTen}");
        await db.SaveChangesAsync();
        return KetQua<HocSinhDong>.Ok(Dong(hs, await db.NguoiDungs.AnyAsync(n => n.HocSinhId == id)));
    }

    /// <summary>Xóa mềm: ẩn khỏi danh sách, chuyển trạng thái Nghỉ học và khóa tài khoản đăng nhập của học sinh.</summary>
    public async Task<KetQua> XoaAsync(int id, NguoiDungHienTai nd)
    {
        var hs = await db.HocSinhs.FirstOrDefaultAsync(x => x.Id == id && !x.DaXoa);
        if (hs is null) return KetQua.That("Không tìm thấy học sinh.");

        hs.DaXoa = true;
        hs.TrangThai = TrangThaiHocSinh.NghiHoc;
        foreach (var tk in await db.NguoiDungs.Where(n => n.HocSinhId == id).ToListAsync())
            tk.BiKhoa = true;
        // Kết thúc các ghi danh đang học để giải phóng chỗ trong lớp
        foreach (var gd in await db.GhiDanhs.Where(g => g.HocSinhId == id && g.TrangThai == TrangThaiGhiDanh.DangHoc).ToListAsync())
        {
            gd.TrangThai = TrangThaiGhiDanh.DaNghi;
            gd.NgayKetThuc = dongHo.HomNay;
        }
        nhatKy.Ghi(nd, "Xóa", "Học sinh", $"{hs.MaHocSinh} – {hs.HoTen}");
        await db.SaveChangesAsync();
        return KetQua.Ok();
    }

    /// <summary>Xuất danh sách ra tệp CSV (UTF-8 có BOM) mở trực tiếp bằng Excel.</summary>
    public async Task<byte[]> XuatCsvAsync(string? tuKhoa, int? khoi, TrangThaiHocSinh? trangThai)
    {
        var ds = await DanhSachAsync(tuKhoa, khoi, trangThai, 1, 100);
        var tatCa = new List<HocSinhDong>(ds.DuLieu);
        for (var t = 2; t <= ds.SoTrang; t++)
            tatCa.AddRange((await DanhSachAsync(tuKhoa, khoi, trangThai, t, 100)).DuLieu);

        var sb = new StringBuilder();
        sb.AppendLine("Mã HS,Họ tên,Ngày sinh,Giới tính,Khối,Trường,SĐT học sinh,Phụ huynh,SĐT phụ huynh,Trạng thái");
        foreach (var x in tatCa)
            sb.AppendLine(string.Join(',', new[]
            {
                x.MaHocSinh, x.HoTen, x.NgaySinh?.ToString("dd/MM/yyyy") ?? "", x.GioiTinh, x.Khoi.ToString(), x.TruongHoc,
                x.SoDienThoai, x.TenPhuHuynh, x.SdtPhuHuynh, TenTrangThai(x.TrangThai)
            }.Select(O)));
        return [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(sb.ToString())];
    }

    public static string TenTrangThai(TrangThaiHocSinh t) => t switch
    {
        TrangThaiHocSinh.DangHoc => "Đang học",
        TrangThaiHocSinh.BaoLuu => "Bảo lưu",
        _ => "Nghỉ học"
    };

    // Ô CSV: bọc ngoặc kép nếu có dấu phẩy; thêm dấu ' trước số điện thoại để Excel không bỏ số 0 đầu
    private static string O(string s)
    {
        if (Regex.IsMatch(s, @"^0\d+$")) s = "'" + s;
        if (s.StartsWith('=') || s.StartsWith('+') || s.StartsWith('-') || s.StartsWith('@')) s = "'" + s;
        return s.Contains(',') || s.Contains('"') ? $"\"{s.Replace("\"", "\"\"")}\"" : s;
    }

    private async Task<string> SinhMaAsync()
    {
        var maCuoi = await db.HocSinhs.OrderByDescending(x => x.MaHocSinh).Select(x => x.MaHocSinh).FirstOrDefaultAsync();
        var so = maCuoi is { Length: > 2 } && int.TryParse(maCuoi[2..], out var n) ? n + 1 : 1;
        return $"HS{so:D4}";
    }

    private static void GanDuLieu(HocSinh hs, HocSinhInput x)
    {
        hs.HoTen = x.HoTen!.Trim();
        hs.NgaySinh = x.NgaySinh;
        hs.GioiTinh = x.GioiTinh?.Trim() ?? "";
        hs.SoDienThoai = x.SoDienThoai?.Trim() ?? "";
        hs.TenPhuHuynh = x.TenPhuHuynh?.Trim() ?? "";
        hs.SdtPhuHuynh = x.SdtPhuHuynh!.Trim();
        hs.TruongHoc = x.TruongHoc?.Trim() ?? "";
        hs.Khoi = x.Khoi;
        hs.TrangThai = x.TrangThai;
    }

    private static HocSinhDong Dong(HocSinh x, bool coTaiKhoan) => new(
        x.Id, x.MaHocSinh, x.HoTen, x.NgaySinh, x.GioiTinh, x.SoDienThoai,
        x.TenPhuHuynh, x.SdtPhuHuynh, x.TruongHoc, x.Khoi, x.TrangThai, coTaiKhoan);
}
