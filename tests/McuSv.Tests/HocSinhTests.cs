using McuSv.Application.HocSinhs;
using McuSv.Application.XacThuc;
using McuSv.Domain;

namespace McuSv.Tests;

/// <summary>
/// Kiểm thử quản lý hồ sơ học sinh (UC Quản lý học sinh).
/// Kỹ thuật: phân vùng tương đương cho từng trường dữ liệu, giá trị biên cho khối lớp (9, 10, 12, 13) và độ dài họ tên.
/// </summary>
public class HocSinhTests : IDisposable
{
    private readonly CsdlThu _csdl = new();
    private readonly HocSinhService _sv;
    private readonly NguoiDungHienTai _qt = new(1, "Quản trị", VaiTro.QuanTri, null);

    public HocSinhTests() => _sv = new HocSinhService(_csdl.Db, _csdl.DongHo, _csdl.NhatKy);
    public void Dispose() => _csdl.Dispose();

    private static HocSinhInput Mau(string hoTen = "Nguyễn Văn A", int khoi = 10, string sdtPh = "0911000001", string? sdt = null, DateOnly? ngaySinh = null) =>
        new(hoTen, ngaySinh, "Nam", sdt, "Nguyễn Văn B", sdtPh, "THPT Hoa Sen", khoi);

    [Theory(DisplayName = "TC-HS-01: Giá trị biên của khối lớp (hợp lệ 10–12)")]
    [InlineData(9, false)]
    [InlineData(10, true)]
    [InlineData(11, true)]
    [InlineData(12, true)]
    [InlineData(13, false)]
    public void KhoiLop_GiaTriBien(int khoi, bool hopLe) =>
        Assert.Equal(hopLe, _sv.KiemTra(Mau(khoi: khoi)) is null);

    [Theory(DisplayName = "TC-HS-02: Họ tên phải có 2–100 ký tự")]
    [InlineData("", false)]
    [InlineData("A", false)]
    [InlineData("An", true)]
    public void HoTen_DoDai(string hoTen, bool hopLe) =>
        Assert.Equal(hopLe, _sv.KiemTra(Mau(hoTen: hoTen)) is null);

    [Fact(DisplayName = "TC-HS-03: Họ tên 101 ký tự bị từ chối, 100 ký tự được nhận")]
    public void HoTen_BienTren()
    {
        Assert.Null(_sv.KiemTra(Mau(hoTen: new string('a', 100))));
        Assert.NotNull(_sv.KiemTra(Mau(hoTen: new string('a', 101))));
    }

    [Theory(DisplayName = "TC-HS-04: Số điện thoại phụ huynh bắt buộc, 10 chữ số bắt đầu bằng 0")]
    [InlineData("0911000001", true)]
    [InlineData("", false)]
    [InlineData("091100000", false)]     // 9 số
    [InlineData("09110000011", false)]   // 11 số
    [InlineData("1911000001", false)]    // không bắt đầu bằng 0
    [InlineData("09110a0001", false)]    // có chữ
    public void SdtPhuHuynh(string sdt, bool hopLe) =>
        Assert.Equal(hopLe, _sv.KiemTra(Mau(sdtPh: sdt)) is null);

    [Fact(DisplayName = "TC-HS-05: Ngày sinh ở tương lai bị từ chối")]
    public void NgaySinhTuongLai()
    {
        var mai = DateOnly.FromDateTime(_csdl.DongHo.BayGio).AddDays(1);
        Assert.Equal("Ngày sinh không được ở tương lai.", _sv.KiemTra(Mau(ngaySinh: mai)));
    }

    [Fact(DisplayName = "TC-HS-06: Thêm học sinh thì mã tự sinh tăng dần HS0001, HS0002")]
    public async Task Them_SinhMa()
    {
        var a = await _sv.ThemAsync(Mau("Học sinh Một"), _qt);
        var b = await _sv.ThemAsync(Mau("Học sinh Hai"), _qt);
        Assert.Equal("HS0001", a.DuLieu!.HocSinh.MaHocSinh);
        Assert.Equal("HS0002", b.DuLieu!.HocSinh.MaHocSinh);
    }

    [Fact(DisplayName = "TC-HS-07: Thêm học sinh kèm tài khoản thì tài khoản đăng nhập được bằng mã học sinh")]
    public async Task Them_TaoTaiKhoan()
    {
        var kq = await _sv.ThemAsync(Mau() with { TaoTaiKhoan = true }, _qt);
        Assert.Equal("hs0001", kq.DuLieu!.TenDangNhap);
        var dn = await new XacThucService(_csdl.Db, _csdl.DongHo, _csdl.NhatKy).DangNhapAsync("hs0001", HocSinhService.MatKhauMacDinh);
        Assert.True(dn.ThanhCong);
        Assert.Equal(VaiTro.HocSinh, dn.DuLieu!.VaiTro);
    }

    [Fact(DisplayName = "TC-HS-08: Xóa mềm thì học sinh biến mất khỏi danh sách và tài khoản bị khóa")]
    public async Task XoaMem()
    {
        var kq = await _sv.ThemAsync(Mau() with { TaoTaiKhoan = true }, _qt);
        var id = kq.DuLieu!.HocSinh.Id;
        Assert.True((await _sv.XoaAsync(id, _qt)).ThanhCong);
        Assert.Equal(0, (await _sv.DanhSachAsync(null, null, null)).TongSo);
        Assert.True(_csdl.Db.HocSinhs.Single(x => x.Id == id).DaXoa);      // vẫn còn trong CSDL
        Assert.True(_csdl.Db.NguoiDungs.Single(x => x.HocSinhId == id).BiKhoa);
    }

    [Fact(DisplayName = "TC-HS-09: Tìm kiếm theo tên, mã hoặc số điện thoại phụ huynh; lọc theo khối")]
    public async Task TimKiem()
    {
        await _sv.ThemAsync(Mau("Trần Minh Khoa", 10, "0911000011"), _qt);
        await _sv.ThemAsync(Mau("Lê Ngọc Hân", 11, "0911000022"), _qt);
        await _sv.ThemAsync(Mau("Phạm Gia Huy", 11, "0911000033"), _qt);
        Assert.Single((await _sv.DanhSachAsync("Khoa", null, null)).DuLieu);
        Assert.Single((await _sv.DanhSachAsync("HS0002", null, null)).DuLieu);
        Assert.Single((await _sv.DanhSachAsync("0911000033", null, null)).DuLieu);
        Assert.Equal(2, (await _sv.DanhSachAsync(null, 11, null)).TongSo);
    }

    [Fact(DisplayName = "TC-HS-10: Phân trang 25 học sinh, 10 dòng mỗi trang thì có 3 trang, trang cuối 5 dòng")]
    public async Task PhanTrang()
    {
        for (var i = 0; i < 25; i++) await _sv.ThemAsync(Mau($"Học sinh {i:D2}"), _qt);
        var t3 = await _sv.DanhSachAsync(null, null, null, 3, 10);
        Assert.Equal(3, t3.SoTrang);
        Assert.Equal(5, t3.DuLieu.Count);
    }

    [Fact(DisplayName = "TC-HS-11: Xuất danh sách ra CSV có BOM UTF-8 và giữ số 0 đầu số điện thoại")]
    public async Task XuatCsv()
    {
        await _sv.ThemAsync(Mau("Nguyễn Thị Ánh"), _qt);
        var bytes = await _sv.XuatCsvAsync(null, null, null);
        Assert.Equal(new byte[] { 0xEF, 0xBB, 0xBF }, bytes[..3]);
        var text = System.Text.Encoding.UTF8.GetString(bytes[3..]);
        Assert.Contains("Nguyễn Thị Ánh", text);
        Assert.Contains("'0911000001", text);
    }
}
