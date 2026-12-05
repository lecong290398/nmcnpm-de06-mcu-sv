using McuSv.Application.LopHocs;
using McuSv.Application.XacThuc;
using McuSv.Domain;

namespace McuSv.Tests;

/// <summary>
/// Kiểm thử quản lý lớp học (UC Quản lý lớp học).
/// Kỹ thuật: giá trị biên cho sĩ số (0, 1, 100, 101), phân vùng tương đương cho lịch học,
/// kiểm thử chuyển đổi trạng thái lớp.
/// </summary>
public class LopHocTests : IDisposable
{
    private readonly CsdlThu _csdl = new();
    private readonly LopHocService _sv;
    private readonly NguoiDungHienTai _qt = new(1, "Quản trị", VaiTro.QuanTri, null);
    private readonly int _gv1, _gv2;

    public LopHocTests()
    {
        _sv = new LopHocService(_csdl.Db, _csdl.DongHo, _csdl.NhatKy);
        _gv1 = _csdl.ThemNguoiDung("gv1", "x", VaiTro.GiaoVien, "Giáo viên 1").Id;
        _gv2 = _csdl.ThemNguoiDung("gv2", "x", VaiTro.GiaoVien, "Giáo viên 2").Id;
    }
    public void Dispose() => _csdl.Dispose();

    private static readonly TimeOnly H17 = new(17, 0), H1830 = new(18, 30);

    private LopHocInput Mau(string ma = "L10A", int siSo = 20, int? gv = null, List<LichHocInput>? lich = null) =>
        new(ma, "Vật lí 10", 10, gv ?? _gv1, siSo, lich ?? [new(2, H17, H1830)]);

    [Theory(DisplayName = "TC-LH-01: Giá trị biên của sĩ số tối đa (hợp lệ 1–100)")]
    [InlineData(0, false)]
    [InlineData(1, true)]
    [InlineData(100, true)]
    [InlineData(101, false)]
    public async Task SiSo_GiaTriBien(int siSo, bool hopLe) =>
        Assert.Equal(hopLe, await _sv.KiemTraAsync(Mau(siSo: siSo)) is null);

    [Fact(DisplayName = "TC-LH-02: Giờ bắt đầu phải trước giờ kết thúc (bằng nhau cũng sai)")]
    public async Task GioHoc()
    {
        Assert.NotNull(await _sv.KiemTraAsync(Mau(lich: [new(2, H1830, H17)])));
        Assert.NotNull(await _sv.KiemTraAsync(Mau(lich: [new(2, H17, H17)])));
    }

    [Fact(DisplayName = "TC-LH-03: Một lớp không có hai ca trong cùng một thứ")]
    public async Task TrungThu() =>
        Assert.Equal("Một lớp không được có hai ca học trong cùng một thứ.",
            await _sv.KiemTraAsync(Mau(lich: [new(2, H17, H1830), new(2, new(19, 0), new(20, 0))])));

    [Fact(DisplayName = "TC-LH-04: Lớp phải có ít nhất một ca học; thứ phải từ 2 đến 8")]
    public async Task LichRongHoacSaiThu()
    {
        Assert.NotNull(await _sv.KiemTraAsync(Mau(lich: [])));
        Assert.NotNull(await _sv.KiemTraAsync(Mau(lich: [new(1, H17, H1830)])));
        Assert.NotNull(await _sv.KiemTraAsync(Mau(lich: [new(9, H17, H1830)])));
        Assert.Null(await _sv.KiemTraAsync(Mau(lich: [new(8, H17, H1830)])));   // Chủ nhật
    }

    [Fact(DisplayName = "TC-LH-05: Giáo viên phụ trách phải là tài khoản Giáo viên")]
    public async Task GiaoVienKhongHopLe()
    {
        var qt = _csdl.ThemNguoiDung("qt2", "x", VaiTro.QuanTri).Id;
        Assert.Equal("Giáo viên phụ trách không hợp lệ.", await _sv.KiemTraAsync(Mau(gv: qt)));
        Assert.Equal("Giáo viên phụ trách không hợp lệ.", await _sv.KiemTraAsync(Mau(gv: 999)));
    }

    [Fact(DisplayName = "TC-LH-06: Mã lớp không được trùng (không phân biệt hoa thường)")]
    public async Task TrungMaLop()
    {
        Assert.True((await _sv.ThemAsync(Mau("L10A"), _qt)).ThanhCong);
        var kq = await _sv.ThemAsync(Mau("l10a"), _qt);
        Assert.False(kq.ThanhCong);
        Assert.Contains("đã tồn tại", kq.Loi);
    }

    [Fact(DisplayName = "TC-LH-07: Giáo viên chỉ thấy lớp mình phụ trách, quản trị thấy tất cả")]
    public async Task PhanQuyenXemLop()
    {
        await _sv.ThemAsync(Mau("L10A", gv: _gv1), _qt);
        await _sv.ThemAsync(Mau("L10B", gv: _gv2), _qt);
        var gv1 = new NguoiDungHienTai(_gv1, "Giáo viên 1", VaiTro.GiaoVien, null);
        Assert.Single(await _sv.DanhSachAsync(gv1));
        Assert.Equal(2, (await _sv.DanhSachAsync(_qt)).Count);
    }

    [Fact(DisplayName = "TC-LH-08: Chuyển trạng thái Nháp sang Đang mở sang Đã đóng; lớp đã đóng không mở lại được")]
    public async Task ChuyenTrangThai()
    {
        var id = (await _sv.ThemAsync(Mau(), _qt)).DuLieu!.Id;
        Assert.True((await _sv.DoiTrangThaiAsync(id, TrangThaiLop.DangMo, _qt)).ThanhCong);
        Assert.True((await _sv.DoiTrangThaiAsync(id, TrangThaiLop.DaDong, _qt)).ThanhCong);
        Assert.False((await _sv.DoiTrangThaiAsync(id, TrangThaiLop.DangMo, _qt)).ThanhCong);
    }

    [Fact(DisplayName = "TC-LH-09: Chỉ xóa được lớp nháp; lớp đang mở thì bị từ chối")]
    public async Task XoaLop()
    {
        var a = (await _sv.ThemAsync(Mau("L10A"), _qt)).DuLieu!.Id;
        var b = (await _sv.ThemAsync(Mau("L10B"), _qt)).DuLieu!.Id;
        await _sv.DoiTrangThaiAsync(b, TrangThaiLop.DangMo, _qt);
        Assert.True((await _sv.XoaAsync(a, _qt)).ThanhCong);
        Assert.False((await _sv.XoaAsync(b, _qt)).ThanhCong);
    }
}
