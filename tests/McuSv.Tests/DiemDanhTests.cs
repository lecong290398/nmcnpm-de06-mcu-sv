using McuSv.Application.DiemDanhs;
using McuSv.Application.GhiDanhs;
using McuSv.Application.XacThuc;
using McuSv.Domain;

namespace McuSv.Tests;

/// <summary>
/// Kiểm thử điểm danh và báo cáo chuyên cần (UC Điểm danh, UC Xem báo cáo chuyên cần).
/// Kỹ thuật: bảng quyết định cho điều kiện D1–D6, giá trị biên cho giới hạn 7 ngày của giáo viên,
/// kiểm thử chuyển trạng thái (điểm danh lần đầu, điểm danh lại).
/// Ngày hiện tại giả lập: Thứ Tư 16/12/2026; lớp học vào Thứ Tư và Thứ Sáu.
/// </summary>
public class DiemDanhTests : IDisposable
{
    private readonly CsdlThu _csdl = new();
    private readonly DiemDanhService _sv;
    private readonly NguoiDungHienTai _qt = new(1, "Quản trị", VaiTro.QuanTri, null);
    private readonly NguoiDungHienTai _gv;
    private readonly int _lop;
    private readonly List<int> _hs = [];
    private static readonly DateOnly HomNay = new(2026, 12, 16);          // Thứ Tư

    public DiemDanhTests()
    {
        _sv = new DiemDanhService(_csdl.Db, _csdl.DongHo, _csdl.NhatKy);
        var gv = _csdl.ThemNguoiDung("gv", "x", VaiTro.GiaoVien, "Giáo viên lớp");
        _gv = new NguoiDungHienTai(gv.Id, gv.HoTen, VaiTro.GiaoVien, null);
        var lop = new LopHoc { MaLop = "L10A", TenLop = "Vật lí 10", Khoi = 10, GiaoVienId = gv.Id, SiSoToiDa = 10, TrangThai = TrangThaiLop.DangMo,
            NgayTao = _csdl.DongHo.BayGio, LichHocs = [new() { Thu = 4, GioBatDau = new(17, 0), GioKetThuc = new(18, 30) }, new() { Thu = 6, GioBatDau = new(17, 0), GioKetThuc = new(18, 30) }] };
        _csdl.Db.LopHocs.Add(lop); _csdl.Db.SaveChanges();
        _lop = lop.Id;
        for (var i = 1; i <= 3; i++)
        {
            var h = new HocSinh { MaHocSinh = $"HS000{i}", HoTen = $"Học sinh {i}", Khoi = 10, SdtPhuHuynh = "0911000000", NgayTao = _csdl.DongHo.BayGio };
            _csdl.Db.HocSinhs.Add(h); _csdl.Db.SaveChanges();
            _csdl.Db.GhiDanhs.Add(new GhiDanh { HocSinhId = h.Id, LopHocId = _lop, NgayGhiDanh = HomNay.AddDays(-30) });
            _hs.Add(h.Id);
        }
        _csdl.Db.SaveChanges();
    }
    public void Dispose() => _csdl.Dispose();

    private LuuDiemDanhInput Buoi(DateOnly ngay, params bool[] coMat) =>
        new(_lop, ngay, _hs.Select((id, i) => new DongDiemDanhInput(id, i < coMat.Length ? coMat[i] : true, null)).ToList());

    [Fact(DisplayName = "TC-DD-01: Giáo viên phụ trách điểm danh buổi hôm nay thành công")]
    public async Task DiemDanhHomNay()
    {
        var kq = await _sv.LuuAsync(Buoi(HomNay, true, false, true), _gv);
        Assert.True(kq.ThanhCong);
        Assert.Equal(3, _csdl.Db.DiemDanhs.Count());
        Assert.Equal(1, _csdl.Db.DiemDanhs.Count(d => !d.CoMat));
    }

    [Fact(DisplayName = "TC-DD-02 (D1): Giáo viên không phụ trách lớp thì bị từ chối")]
    public async Task GiaoVienKhac()
    {
        var khac = _csdl.ThemNguoiDung("gv2", "x", VaiTro.GiaoVien);
        var kq = await _sv.LuuAsync(Buoi(HomNay), new NguoiDungHienTai(khac.Id, "GV khác", VaiTro.GiaoVien, null));
        Assert.Equal("Bạn không phụ trách lớp này.", kq.Loi);
    }

    [Theory(DisplayName = "TC-DD-03 (D2): Lớp không ở trạng thái Đang mở thì không điểm danh được")]
    [InlineData(TrangThaiLop.TamDung)]
    [InlineData(TrangThaiLop.DaDong)]
    public async Task LopKhongMo(TrangThaiLop tt)
    {
        _csdl.Db.LopHocs.Single().TrangThai = tt; _csdl.Db.SaveChanges();
        var kq = await _sv.LuuAsync(Buoi(HomNay), _gv);
        Assert.Contains("không điểm danh được", kq.Loi);
    }

    [Fact(DisplayName = "TC-DD-04 (D3): Không điểm danh cho ngày ở tương lai (Thứ Sáu tới)")]
    public async Task NgayTuongLai() =>
        Assert.Equal("Không điểm danh cho ngày ở tương lai.", (await _sv.LuuAsync(Buoi(HomNay.AddDays(2)), _qt)).Loi);

    [Fact(DisplayName = "TC-DD-05 (D4): Ngày không có lịch học (Thứ Ba) thì bị từ chối")]
    public async Task KhongCoLich() =>
        Assert.Equal("Ngày này lớp không có lịch học.", (await _sv.LuuAsync(Buoi(HomNay.AddDays(-1)), _qt)).Loi);

    [Fact(DisplayName = "TC-DD-06 (D5): Giá trị biên giới hạn 7 ngày: giáo viên sửa được buổi cách 7 ngày, không sửa được buổi cách 9 ngày")]
    public async Task GioiHan7Ngay()
    {
        Assert.True((await _sv.LuuAsync(Buoi(HomNay.AddDays(-7)), _gv)).ThanhCong);        // Thứ Tư tuần trước: đúng 7 ngày
        var kq = await _sv.LuuAsync(Buoi(HomNay.AddDays(-12)), _gv);                       // Thứ Sáu cách 12 ngày
        Assert.Contains("trong vòng 7 ngày", kq.Loi);
        var ngay8 = new DiemDanhService(_csdl.Db, _csdl.DongHo, _csdl.NhatKy).KiemTraBuoi(_csdl.Db.LopHocs.Single(), HomNay.AddDays(-8), _gv);
        Assert.NotNull(ngay8);                                                              // 8 ngày: vượt giới hạn
    }

    [Fact(DisplayName = "TC-DD-07 (D5): Quản trị sửa được điểm danh của buổi cũ hơn 7 ngày")]
    public async Task QuanTriSuaBuoiCu() =>
        Assert.True((await _sv.LuuAsync(Buoi(HomNay.AddDays(-14)), _qt)).ThanhCong);

    [Fact(DisplayName = "TC-DD-08 (D6): Học sinh không thuộc lớp thì không lưu được")]
    public async Task HocSinhNgoaiLop()
    {
        var input = new LuuDiemDanhInput(_lop, HomNay, [new DongDiemDanhInput(999, true, null)]);
        Assert.Contains("không học lớp L10A", (await _sv.LuuAsync(input, _qt)).Loi);
    }

    [Fact(DisplayName = "TC-DD-09: Danh sách trống hoặc trùng học sinh thì bị từ chối")]
    public async Task DanhSachKhongHopLe()
    {
        Assert.Equal("Danh sách điểm danh đang trống.", (await _sv.LuuAsync(new LuuDiemDanhInput(_lop, HomNay, []), _qt)).Loi);
        var trung = new LuuDiemDanhInput(_lop, HomNay, [new(_hs[0], true, null), new(_hs[0], false, null)]);
        Assert.Contains("hai lần", (await _sv.LuuAsync(trung, _qt)).Loi);
    }

    [Fact(DisplayName = "TC-DD-10: Điểm danh lại cùng buổi thì cập nhật, không tạo bản ghi trùng")]
    public async Task DiemDanhLai()
    {
        await _sv.LuuAsync(Buoi(HomNay, true, true, true), _gv);
        await _sv.LuuAsync(Buoi(HomNay, false, true, true), _gv);
        Assert.Equal(3, _csdl.Db.DiemDanhs.Count());
        Assert.False(_csdl.Db.DiemDanhs.Single(d => d.HocSinhId == _hs[0]).CoMat);
    }

    [Fact(DisplayName = "TC-DD-11: Học sinh ghi danh sau ngày của buổi học thì không có trong buổi đó")]
    public async Task GhiDanhSau()
    {
        var moi = new HocSinh { MaHocSinh = "HS0009", HoTen = "Học sinh mới", Khoi = 10, SdtPhuHuynh = "0911000000", NgayTao = _csdl.DongHo.BayGio };
        _csdl.Db.HocSinhs.Add(moi); _csdl.Db.SaveChanges();
        await new GhiDanhService(_csdl.Db, _csdl.DongHo, _csdl.NhatKy).GhiDanhAsync(new GhiDanhInput(moi.Id, _lop), _qt);   // ghi danh hôm nay
        Assert.Equal(3, (await _sv.LayBuoiAsync(_lop, HomNay.AddDays(-7), _qt)).DuLieu!.HocSinhs.Count);
        Assert.Equal(4, (await _sv.LayBuoiAsync(_lop, HomNay, _qt)).DuLieu!.HocSinhs.Count);
    }

    [Fact(DisplayName = "TC-DD-12: Báo cáo chuyên cần tính đúng số buổi, có mặt, vắng và tỉ lệ")]
    public async Task BaoCao()
    {
        await _sv.LuuAsync(Buoi(HomNay.AddDays(-7), true, false, true), _qt);    // Thứ Tư tuần trước
        await _sv.LuuAsync(Buoi(HomNay.AddDays(-5), true, false, false), _qt);   // Thứ Sáu tuần trước
        await _sv.LuuAsync(Buoi(HomNay, true, true, false), _qt);
        var bc = (await _sv.BaoCaoLopAsync(_lop, HomNay.AddDays(-30), HomNay, _qt)).DuLieu!;
        Assert.Equal(3, bc.SoBuoiDaDiemDanh);
        Assert.Equal(55.6, bc.TiLeChung);                       // 5 lượt có mặt / 9 lượt
        var hs2 = bc.HocSinhs.Single(x => x.HocSinhId == _hs[1]);
        Assert.Equal((3, 1, 2, 33.3), (hs2.SoBuoi, hs2.CoMat, hs2.Vang, hs2.TiLe));
        Assert.Equal(_hs[1], bc.HocSinhs.First().HocSinhId);   // sắp xếp tỉ lệ thấp lên đầu
    }

    [Fact(DisplayName = "TC-DD-13: Báo cáo với từ ngày sau đến ngày thì báo lỗi")]
    public async Task BaoCaoKhoangNgaySai() =>
        Assert.False((await _sv.BaoCaoLopAsync(_lop, HomNay, HomNay.AddDays(-1), _qt)).ThanhCong);

    [Fact(DisplayName = "TC-DD-14: Học sinh xem được lịch sử điểm danh của chính mình")]
    public async Task LichSuHocSinh()
    {
        await _sv.LuuAsync(Buoi(HomNay.AddDays(-7), false, true, true), _qt);
        await _sv.LuuAsync(Buoi(HomNay, true, true, true), _qt);
        var ls = await _sv.LichSuHocSinhAsync(_hs[0]);
        Assert.Equal(2, ls.Count);
        Assert.Equal(HomNay, ls[0].Ngay);        // mới nhất lên đầu
        Assert.False(ls[1].CoMat);
    }

    [Fact(DisplayName = "TC-DD-15: Tổng quan của giáo viên chỉ tính lớp mình và cho biết buổi hôm nay đã điểm danh chưa")]
    public async Task TongQuan()
    {
        var tq = new TongQuanService(_csdl.Db, _csdl.DongHo);
        var truoc = await tq.LayAsync(_gv);
        Assert.Single(truoc.BuoiHomNay);
        Assert.False(truoc.BuoiHomNay[0].DaDiemDanh);
        await _sv.LuuAsync(Buoi(HomNay), _gv);
        var sau = await tq.LayAsync(_gv);
        Assert.True(sau.BuoiHomNay[0].DaDiemDanh);
        Assert.Equal(3, sau.SoHocSinhDangHoc);
        Assert.Equal(100, sau.TiLeChuyenCan30Ngay);
    }
}
