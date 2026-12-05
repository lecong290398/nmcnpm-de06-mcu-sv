using McuSv.Application.GhiDanhs;
using McuSv.Application.HocSinhs;
using McuSv.Application.LopHocs;
using McuSv.Application.XacThuc;
using McuSv.Domain;

namespace McuSv.Tests;

/// <summary>
/// Kiểm thử đơn vị cho quy tắc ghi danh (UC Ghi danh học sinh vào lớp).
/// Kỹ thuật: bảng quyết định với 4 điều kiện (C1 học sinh hợp lệ, C2 lớp đang mở, C3 chưa có trong lớp, C4 lớp còn chỗ),
/// phân vùng tương đương cho trạng thái học sinh và trạng thái lớp, giá trị biên cho sĩ số.
/// </summary>
public class GhiDanhTests : IDisposable
{
    private readonly CsdlThu _csdl = new();
    private readonly GhiDanhService _sv;
    private readonly NguoiDungHienTai _qt = new(1, "Quản trị", VaiTro.QuanTri, null);
    private readonly int _gv;

    public GhiDanhTests()
    {
        _sv = new GhiDanhService(_csdl.Db, _csdl.DongHo, _csdl.NhatKy);
        _gv = _csdl.ThemNguoiDung("gv", "x", VaiTro.GiaoVien).Id;
    }
    public void Dispose() => _csdl.Dispose();

    private int TaoHocSinh(TrangThaiHocSinh tt = TrangThaiHocSinh.DangHoc, string? ten = null)
    {
        var n = _csdl.Db.HocSinhs.Count() + 1;
        var h = new HocSinh { MaHocSinh = $"HS{n:D4}", HoTen = ten ?? $"Học sinh {n}", Khoi = 10, SdtPhuHuynh = "0911000000", TrangThai = tt, NgayTao = _csdl.DongHo.BayGio };
        _csdl.Db.HocSinhs.Add(h); _csdl.Db.SaveChanges();
        return h.Id;
    }

    private int TaoLop(int siSo = 3, TrangThaiLop tt = TrangThaiLop.DangMo, string ma = "L10A")
    {
        var l = new LopHoc { MaLop = ma, TenLop = "Vật lí 10", Khoi = 10, GiaoVienId = _gv, SiSoToiDa = siSo, TrangThai = tt, NgayTao = _csdl.DongHo.BayGio,
            LichHocs = [new() { Thu = 4, GioBatDau = new(17, 0), GioKetThuc = new(18, 30) }] };
        _csdl.Db.LopHocs.Add(l); _csdl.Db.SaveChanges();
        return l.Id;
    }

    private Task<Application.Chung.KetQua<HocSinhTrongLop>> GD(int hs, int lop) => _sv.GhiDanhAsync(new GhiDanhInput(hs, lop), _qt);

    // ---------------- Bảng quyết định ----------------

    [Fact(DisplayName = "TC-GD-01 (R1): Đủ 4 điều kiện thì ghi danh thành công")]
    public async Task R1_ThanhCong()
    {
        var kq = await GD(TaoHocSinh(), TaoLop());
        Assert.True(kq.ThanhCong);
        Assert.Equal(TrangThaiGhiDanh.DangHoc, kq.DuLieu!.TrangThai);
        Assert.Equal(_csdl.DongHo.BayGio.Date, kq.DuLieu.NgayGhiDanh.ToDateTime(TimeOnly.MinValue));
    }

    [Theory(DisplayName = "TC-GD-02 (R2): Học sinh không hợp lệ (C1 sai) thì bị từ chối")]
    [InlineData(TrangThaiHocSinh.BaoLuu, "Bảo lưu")]
    [InlineData(TrangThaiHocSinh.NghiHoc, "Nghỉ học")]
    public async Task R2_HocSinhKhongDangHoc(TrangThaiHocSinh tt, string ten)
    {
        var kq = await GD(TaoHocSinh(tt), TaoLop());
        Assert.False(kq.ThanhCong);
        Assert.Contains(ten, kq.Loi);
    }

    [Fact(DisplayName = "TC-GD-03 (R2): Học sinh không tồn tại hoặc đã bị xóa thì bị từ chối")]
    public async Task R2_HocSinhKhongTonTai()
    {
        var lop = TaoLop();
        Assert.Equal("Không tìm thấy học sinh.", (await GD(999, lop)).Loi);
        var hs = TaoHocSinh();
        await new HocSinhService(_csdl.Db, _csdl.DongHo, _csdl.NhatKy).XoaAsync(hs, _qt);
        Assert.Equal("Không tìm thấy học sinh.", (await GD(hs, lop)).Loi);
    }

    [Theory(DisplayName = "TC-GD-04 (R3): Lớp không ở trạng thái Đang mở (C2 sai) thì bị từ chối")]
    [InlineData(TrangThaiLop.Nhap)]
    [InlineData(TrangThaiLop.TamDung)]
    [InlineData(TrangThaiLop.DaDong)]
    public async Task R3_LopKhongMo(TrangThaiLop tt)
    {
        var kq = await GD(TaoHocSinh(), TaoLop(tt: tt));
        Assert.False(kq.ThanhCong);
        Assert.Contains("chỉ ghi danh được khi lớp đang mở", kq.Loi);
    }

    [Fact(DisplayName = "TC-GD-05 (R4): Học sinh đã có trong lớp (C3 sai) thì bị từ chối")]
    public async Task R4_Trung()
    {
        var hs = TaoHocSinh(); var lop = TaoLop();
        Assert.True((await GD(hs, lop)).ThanhCong);
        var kq = await GD(hs, lop);
        Assert.False(kq.ThanhCong);
        Assert.Contains("đã có trong lớp", kq.Loi);
    }

    [Fact(DisplayName = "TC-GD-06 (R5): Lớp đã đủ sĩ số (C4 sai) thì bị từ chối")]
    public async Task R5_DuSiSo()
    {
        var lop = TaoLop(siSo: 1);
        Assert.True((await GD(TaoHocSinh(), lop)).ThanhCong);
        var kq = await GD(TaoHocSinh(), lop);
        Assert.False(kq.ThanhCong);
        Assert.Equal("Lớp L10A đã đủ sĩ số (1/1).", kq.Loi);
    }

    // ---------------- Giá trị biên của sĩ số ----------------

    [Fact(DisplayName = "TC-GD-07: Sĩ số 3: học sinh thứ 1, 2, 3 vào được; học sinh thứ 4 bị từ chối")]
    public async Task SiSo_GiaTriBien()
    {
        var lop = TaoLop(siSo: 3);
        for (var i = 1; i <= 3; i++) Assert.True((await GD(TaoHocSinh(), lop)).ThanhCong, $"học sinh thứ {i}");
        Assert.False((await GD(TaoHocSinh(), lop)).ThanhCong);
    }

    [Fact(DisplayName = "TC-GD-08: Học sinh nghỉ thì giải phóng chỗ, học sinh khác vào được")]
    public async Task KetThuc_GiaiPhongCho()
    {
        var lop = TaoLop(siSo: 1);
        var gd = (await GD(TaoHocSinh(), lop)).DuLieu!;
        Assert.True((await _sv.KetThucAsync(gd.GhiDanhId, TrangThaiGhiDanh.DaNghi, _qt)).ThanhCong);
        Assert.True((await GD(TaoHocSinh(), lop)).ThanhCong);
    }

    [Fact(DisplayName = "TC-GD-09: Học sinh đã nghỉ có thể ghi danh lại vào chính lớp đó, lịch sử cũ được giữ")]
    public async Task GhiDanhLai()
    {
        var hs = TaoHocSinh(); var lop = TaoLop();
        var gd = (await GD(hs, lop)).DuLieu!;
        await _sv.KetThucAsync(gd.GhiDanhId, TrangThaiGhiDanh.DaNghi, _qt);
        Assert.True((await GD(hs, lop)).ThanhCong);
        Assert.Equal(2, _csdl.Db.GhiDanhs.Count(g => g.HocSinhId == hs && g.LopHocId == lop));
    }

    [Fact(DisplayName = "TC-GD-10: Xóa học sinh thì ghi danh chuyển sang Đã nghỉ và sĩ số giảm")]
    public async Task XoaHocSinh_KetThucGhiDanh()
    {
        var lop = TaoLop(); var hs = TaoHocSinh();
        await GD(hs, lop);
        await new HocSinhService(_csdl.Db, _csdl.DongHo, _csdl.NhatKy).XoaAsync(hs, _qt);
        Assert.Equal(TrangThaiGhiDanh.DaNghi, _csdl.Db.GhiDanhs.Single().TrangThai);
        Assert.Equal(0, await new LopHocService(_csdl.Db, _csdl.DongHo, _csdl.NhatKy).DemSiSoAsync(lop));
    }

    [Fact(DisplayName = "TC-GD-11: Đóng lớp thì các học sinh đang học chuyển sang Hoàn thành")]
    public async Task DongLop_HoanThanh()
    {
        var lop = TaoLop();
        await GD(TaoHocSinh(), lop); await GD(TaoHocSinh(), lop);
        await new LopHocService(_csdl.Db, _csdl.DongHo, _csdl.NhatKy).DoiTrangThaiAsync(lop, TrangThaiLop.DaDong, _qt);
        Assert.All(_csdl.Db.GhiDanhs.ToList(), g => Assert.Equal(TrangThaiGhiDanh.HoanThanh, g.TrangThai));
    }

    [Fact(DisplayName = "TC-GD-12: Không giảm sĩ số tối đa xuống dưới số học sinh đang học")]
    public async Task GiamSiSo()
    {
        var lop = TaoLop(siSo: 3);
        await GD(TaoHocSinh(), lop); await GD(TaoHocSinh(), lop);
        var sv = new LopHocService(_csdl.Db, _csdl.DongHo, _csdl.NhatKy);
        var input = new LopHocInput("L10A", "Vật lí 10", 10, _gv, 1, [new(4, new(17, 0), new(18, 30))]);
        Assert.Contains("không được nhỏ hơn", await sv.KiemTraAsync(input, lop));
        Assert.Null(await sv.KiemTraAsync(input with { SiSoToiDa = 2 }, lop));
    }

    [Fact(DisplayName = "TC-GD-13: Danh sách ứng viên không có học sinh đã ở trong lớp, bảo lưu hoặc nghỉ học")]
    public async Task UngVien()
    {
        var lop = TaoLop();
        var trongLop = TaoHocSinh(); await GD(trongLop, lop);
        TaoHocSinh(TrangThaiHocSinh.BaoLuu);
        var hopLe = TaoHocSinh();
        var ds = await _sv.UngVienAsync(lop, null);
        Assert.Equal([hopLe], ds.Select(x => x.Id));
    }

    [Fact(DisplayName = "TC-GD-14: Giáo viên không phụ trách lớp thì không xem được danh sách lớp")]
    public async Task PhanQuyenDanhSachLop()
    {
        var lop = TaoLop();
        var gvKhac = new NguoiDungHienTai(_csdl.ThemNguoiDung("gvkhac", "x", VaiTro.GiaoVien).Id, "GV khác", VaiTro.GiaoVien, null);
        var gvLop = new NguoiDungHienTai(_gv, "GV lớp", VaiTro.GiaoVien, null);
        Assert.Null(await _sv.DanhSachTheoLopAsync(lop, gvKhac));
        Assert.NotNull(await _sv.DanhSachTheoLopAsync(lop, gvLop));
    }
}
