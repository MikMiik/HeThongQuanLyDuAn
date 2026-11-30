using System.Globalization;
using HeThongQuanLyDuAn.Enums;
using HeThongQuanLyDuAn.Interfaces;
using HeThongQuanLyDuAn.Models;

namespace HeThongQuanLyDuAn.Services;

public class BaoCaoService : IBaoCaoService
{
    private readonly IRepository<ChuDauTu> _cdtRepo;
    private readonly IRepository<NhaThau> _ntRepo;
    private readonly IRepository<DuAn> _duAnRepo;
    private readonly IRepository<HopDong> _hopDongRepo;
    private readonly IRepository<HangMuc> _hangMucRepo;
    private readonly IRepository<NghiemThu> _nghiemThuRepo;
    private readonly IRepository<GiaiNgan> _giaiNganRepo;

    public BaoCaoService(
        IRepository<ChuDauTu> cdtRepo,
        IRepository<NhaThau> ntRepo,
        IRepository<DuAn> duAnRepo,
        IRepository<HopDong> hopDongRepo,
        IRepository<HangMuc> hangMucRepo,
        IRepository<NghiemThu> nghiemThuRepo,
        IRepository<GiaiNgan> giaiNganRepo)
    {
        _cdtRepo = cdtRepo;
        _ntRepo = ntRepo;
        _duAnRepo = duAnRepo;
        _hopDongRepo = hopDongRepo;
        _hangMucRepo = hangMucRepo;
        _nghiemThuRepo = nghiemThuRepo;
        _giaiNganRepo = giaiNganRepo;
    }

    public BaoCaoBang ThongKeVonChuDauTu()
    {
        string[] headers = { "Mã CĐT", "Tên chủ đầu tư", "Số dự án", "Tổng vốn dự toán (VNĐ)" };
        var duAns = _duAnRepo.GetAll();

        var rows = _cdtRepo.GetAll().Select(cdt =>
        {
            var dsDuAn = duAns.Where(d => string.Equals(d.MaChuDauTu, cdt.Id, StringComparison.OrdinalIgnoreCase)).ToList();
            decimal tongVon = dsDuAn.Sum(d => d.TongVonDuToan);
            return new[]
            {
                cdt.Id, cdt.TenDoiTac, dsDuAn.Count.ToString(), FormatMoney(tongVon)
            };
        }).ToList();

        return new BaoCaoBang(headers, rows);
    }

    public BaoCaoBang DanhSachHangMucKhongDat()
    {
        string[] headers = { "Mã NT", "Mã HM", "Tên hạng mục", "Hợp đồng", "Ngày NT", "Ghi chú" };
        var hangMucs = _hangMucRepo.GetAll()
            .ToDictionary(h => h.Id, h => h, StringComparer.OrdinalIgnoreCase);

        var rows = _nghiemThuRepo.GetAll()
            .Where(n => n.KetQua == KetQuaNghiemThu.KhongDat)
            .OrderByDescending(n => n.NgayNghiemThu)
            .Select(n =>
            {
                hangMucs.TryGetValue(n.MaHangMuc, out var hm);
                return new[]
                {
                    n.Id,
                    n.MaHangMuc,
                    hm?.TenHangMuc ?? "(Không rõ)",
                    hm?.MaHopDong ?? "-",
                    FormatDate(n.NgayNghiemThu),
                    n.GhiChu
                };
            }).ToList();

        return new BaoCaoBang(headers, rows);
    }

    public BaoCaoBang ThongKeGiaiNganTheoQuy()
    {
        string[] headers = { "Năm", "Quý", "Số đợt giải ngân", "Tổng tiền giải ngân (VNĐ)" };

        var rows = _giaiNganRepo.GetAll()
            .Where(g => g.TrangThai == TrangThaiGiaiNgan.ThanhCong)
            .GroupBy(g => new { g.NgayGiaiNgan.Year, Quy = (g.NgayGiaiNgan.Month - 1) / 3 + 1 })
            .OrderBy(gr => gr.Key.Year)
            .ThenBy(gr => gr.Key.Quy)
            .Select(gr => new[]
            {
                gr.Key.Year.ToString(),
                $"Q{gr.Key.Quy}",
                gr.Count().ToString(),
                FormatMoney(gr.Sum(x => x.SoTienGiaiNgan))
            }).ToList();

        return new BaoCaoBang(headers, rows);
    }

    public BaoCaoBang TyLeHoanThanhNhaThau()
    {
        string[] headers = { "Mã NT", "Tên nhà thầu", "Số HĐ", "HM hoàn thành / Tổng HM", "Tỷ lệ (%)" };
        var hopDongs = _hopDongRepo.GetAll();
        var hangMucs = _hangMucRepo.GetAll();

        var rows = _ntRepo.GetAll().Select(nt =>
        {
            var maHds = hopDongs
                .Where(h => string.Equals(h.MaNhaThau, nt.Id, StringComparison.OrdinalIgnoreCase))
                .Select(h => h.Id)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var dsHm = hangMucs.Where(hm => maHds.Contains(hm.MaHopDong)).ToList();
            int tongHm = dsHm.Count;
            int hoanThanh = dsHm.Count(hm => hm.TrangThai == TrangThaiHangMuc.HoanThanh);
            double tyLe = tongHm == 0 ? 0 : Math.Round((double)hoanThanh * 100 / tongHm, 1);

            return new[]
            {
                nt.Id,
                nt.TenDoiTac,
                maHds.Count.ToString(),
                $"{hoanThanh}/{tongHm}",
                $"{tyLe:N1}%"
            };
        }).ToList();

        return new BaoCaoBang(headers, rows);
    }

    public BaoCaoBang TienDoGiaiNganDuAn()
    {
        string[] headers = { "Mã DA", "Tên dự án", "Tổng vốn", "Đã giải ngân", "Còn lại", "Tỷ lệ (%)" };
        var hopDongs = _hopDongRepo.GetAll();
        var giaiNgans = _giaiNganRepo.GetAll()
            .Where(g => g.TrangThai == TrangThaiGiaiNgan.ThanhCong)
            .ToList();

        var rows = _duAnRepo.GetAll().Select(da =>
        {
            var maHds = hopDongs
                .Where(h => string.Equals(h.MaDuAn, da.Id, StringComparison.OrdinalIgnoreCase))
                .Select(h => h.Id)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            decimal daGiaiNgan = giaiNgans
                .Where(g => maHds.Contains(g.MaHopDong))
                .Sum(g => g.SoTienGiaiNgan);

            decimal conLai = da.TongVonDuToan - daGiaiNgan;
            decimal tyLe = da.TongVonDuToan <= 0 ? 0 : Math.Round(daGiaiNgan * 100 / da.TongVonDuToan, 1);

            return new[]
            {
                da.Id,
                da.TenDuAn,
                FormatMoney(da.TongVonDuToan),
                FormatMoney(daGiaiNgan),
                FormatMoney(conLai),
                $"{tyLe:N1}%"
            };
        }).ToList();

        return new BaoCaoBang(headers, rows);
    }

    public BaoCaoBang CanhBaoHopDongQuaHan()
    {
        string[] headers = { "Mã HĐ", "Tên hợp đồng", "Dự án", "Ngày hết hạn", "Tình trạng" };
        DateTime homNay = DateTime.Today;
        var duAnDict = _duAnRepo.GetAll()
            .ToDictionary(d => d.Id, d => d, StringComparer.OrdinalIgnoreCase);

        var rows = _hopDongRepo.GetAll()
            .Where(hd =>
            {
                if (duAnDict.TryGetValue(hd.MaDuAn, out var da) &&
                    da.TrangThai is TrangThaiDuAn.HoanThanh or TrangThaiDuAn.DongDuAn)
                    return false;

                return (hd.NgayHetHan.Date - homNay).Days <= 30;
            })
            .OrderBy(hd => hd.NgayHetHan)
            .Select(hd =>
            {
                int conLai = (hd.NgayHetHan.Date - homNay).Days;
                string tinhTrang = conLai < 0 ? $"Quá hạn {-conLai} ngày" : $"Còn {conLai} ngày";
                return new[]
                {
                    hd.Id, hd.TenHopDong, hd.MaDuAn, FormatDate(hd.NgayHetHan), tinhTrang
                };
            }).ToList();

        return new BaoCaoBang(headers, rows);
    }

    private static string FormatDate(DateTime date) =>
        date.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

    private static string FormatMoney(decimal value) =>
        value.ToString("N0", CultureInfo.InvariantCulture);
}
