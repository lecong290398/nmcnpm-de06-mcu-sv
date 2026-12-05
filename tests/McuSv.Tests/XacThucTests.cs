using McuSv.Application.XacThuc;
using McuSv.Domain;

namespace McuSv.Tests;

/// <summary>
/// Kiểm thử chức năng đăng nhập (UC Đăng nhập).
/// Kỹ thuật: phân vùng tương đương (đúng / sai / trống / bị khóa) và giá trị biên cho số lần sai (4 và 5).
/// </summary>
public class XacThucTests : IDisposable
{
    private readonly CsdlThu _csdl = new();
    private readonly XacThucService _sv;

    public XacThucTests()
    {
        _sv = new XacThucService(_csdl.Db, _csdl.DongHo, _csdl.NhatKy);
        _csdl.ThemNguoiDung("quantri", "MatKhau@1", VaiTro.QuanTri, "Quản trị viên");
    }

    public void Dispose() => _csdl.Dispose();

    [Fact(DisplayName = "TC-DN-01: Đúng tên và mật khẩu thì đăng nhập thành công")]
    public async Task DungThongTin_ThanhCong()
    {
        var kq = await _sv.DangNhapAsync("quantri", "MatKhau@1");
        Assert.True(kq.ThanhCong);
        Assert.Equal(VaiTro.QuanTri, kq.DuLieu!.VaiTro);
    }

    [Theory(DisplayName = "TC-DN-02: Để trống tên hoặc mật khẩu thì báo lỗi")]
    [InlineData("", "MatKhau@1")]
    [InlineData("   ", "MatKhau@1")]
    [InlineData("quantri", "")]
    [InlineData(null, null)]
    public async Task DeTrong_BaoLoi(string? ten, string? matKhau)
    {
        var kq = await _sv.DangNhapAsync(ten, matKhau);
        Assert.False(kq.ThanhCong);
        Assert.Equal("Vui lòng nhập tên đăng nhập và mật khẩu.", kq.Loi);
    }

    [Fact(DisplayName = "TC-DN-03: Tên đăng nhập không tồn tại thì báo lỗi chung, không lộ tài khoản nào có thật")]
    public async Task SaiTen_BaoLoiChung()
    {
        var kq = await _sv.DangNhapAsync("khongco", "MatKhau@1");
        Assert.False(kq.ThanhCong);
        Assert.Equal("Sai tên đăng nhập hoặc mật khẩu.", kq.Loi);
    }

    [Fact(DisplayName = "TC-DN-04: Tên đăng nhập không phân biệt chữ hoa và khoảng trắng hai đầu")]
    public async Task TenKhongPhanBietHoaThuong()
    {
        var kq = await _sv.DangNhapAsync("  QuanTri ", "MatKhau@1");
        Assert.True(kq.ThanhCong);
    }

    [Fact(DisplayName = "TC-DN-05: Sai mật khẩu 4 lần (cận dưới ngưỡng) thì chưa bị khóa")]
    public async Task Sai4Lan_ChuaKhoa()
    {
        for (var i = 0; i < 4; i++) await _sv.DangNhapAsync("quantri", "sai");
        var kq = await _sv.DangNhapAsync("quantri", "MatKhau@1");
        Assert.True(kq.ThanhCong);
    }

    [Fact(DisplayName = "TC-DN-06: Sai mật khẩu 5 lần (đúng ngưỡng) thì tạm khóa, nhập đúng vẫn bị từ chối")]
    public async Task Sai5Lan_TamKhoa()
    {
        for (var i = 0; i < 5; i++) await _sv.DangNhapAsync("quantri", "sai");
        var kq = await _sv.DangNhapAsync("quantri", "MatKhau@1");
        Assert.False(kq.ThanhCong);
        Assert.StartsWith("Bạn nhập sai quá nhiều lần", kq.Loi);
    }

    [Fact(DisplayName = "TC-DN-07: Hết 15 phút tạm khóa thì đăng nhập lại được")]
    public async Task HetTamKhoa_DangNhapLaiDuoc()
    {
        for (var i = 0; i < 5; i++) await _sv.DangNhapAsync("quantri", "sai");
        _csdl.DongHo.BayGio = _csdl.DongHo.BayGio.AddMinutes(15).AddSeconds(1);
        var kq = await _sv.DangNhapAsync("quantri", "MatKhau@1");
        Assert.True(kq.ThanhCong);
    }

    [Fact(DisplayName = "TC-DN-08: Đăng nhập đúng thì xóa bộ đếm số lần sai")]
    public async Task DungThi_XoaBoDem()
    {
        for (var i = 0; i < 3; i++) await _sv.DangNhapAsync("quantri", "sai");
        await _sv.DangNhapAsync("quantri", "MatKhau@1");
        Assert.Equal(0, _csdl.Db.NguoiDungs.Single(x => x.TenDangNhap == "quantri").SoLanSai);
    }

    [Fact(DisplayName = "TC-DN-09: Tài khoản bị quản trị khóa thì không đăng nhập được")]
    public async Task TaiKhoanBiKhoa_TuChoi()
    {
        var nd = _csdl.ThemNguoiDung("gv.khoa", "MatKhau@1", VaiTro.GiaoVien);
        nd.BiKhoa = true;
        await _csdl.Db.SaveChangesAsync();
        var kq = await _sv.DangNhapAsync("gv.khoa", "MatKhau@1");
        Assert.False(kq.ThanhCong);
        Assert.Contains("đã bị khóa", kq.Loi);
    }

    [Fact(DisplayName = "TC-DN-10: Mật khẩu được băm có muối, không lưu mật khẩu gốc")]
    public void BamMatKhau_CoMuoi()
    {
        var a = BamMatKhau.Bam("MatKhau@1");
        var b = BamMatKhau.Bam("MatKhau@1");
        Assert.NotEqual(a, b);
        Assert.DoesNotContain("MatKhau@1", a);
        Assert.True(BamMatKhau.KiemTra("MatKhau@1", a));
        Assert.False(BamMatKhau.KiemTra("matkhau@1", a));
    }
}
