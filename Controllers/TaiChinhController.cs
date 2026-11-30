using HeThongQuanLyDuAn.Enums;
using HeThongQuanLyDuAn.Exceptions;
using HeThongQuanLyDuAn.Interfaces;
using HeThongQuanLyDuAn.Models;
using HeThongQuanLyDuAn.Views;

namespace HeThongQuanLyDuAn.Controllers;

public class TaiChinhController
{
    private readonly TaiChinhView _view;
    private readonly IRepository<KeHoachVon> _khvRepo;
    private readonly IRepository<GiaiNgan> _gnRepo;
    private readonly IRepository<DuAn> _duAnRepo;
    private readonly IRepository<HopDong> _hdRepo;
    private readonly IRepository<HangMuc> _hmRepo;
    private readonly IRepository<NghiemThu> _ntRepo;

    public TaiChinhController(
        TaiChinhView view,
        IRepository<KeHoachVon> khvRepo,
        IRepository<GiaiNgan> gnRepo,
        IRepository<DuAn> duAnRepo,
        IRepository<HopDong> hdRepo,
        IRepository<HangMuc> hmRepo,
        IRepository<NghiemThu> ntRepo)
    {
        _view = view;
        _khvRepo = khvRepo;
        _gnRepo = gnRepo;
        _duAnRepo = duAnRepo;
        _hdRepo = hdRepo;
        _hmRepo = hmRepo;
        _ntRepo = ntRepo;
    }

    public void XuLyMenu()
    {
        while (true)
        {
            _view.ShowMenu();
            int chon = _view.ChonChucNang();
            if (chon == 0) return;

            try
            {
                switch (chon)
                {
                    case 1: LapKeHoachVon(); break;
                    case 2: SuaKeHoachVon(); break;
                    case 3: XoaKeHoachVon(); break;
                    case 4: _view.HienThiDanhSachKeHoachVon(_khvRepo.GetAll()); break;
                    case 5: TaoGiaiNgan(); break;
                    case 6: CapNhatTrangThaiGiaiNgan(); break;
                    case 7: _view.HienThiDanhSachGiaiNgan(_gnRepo.GetAll()); break;
                }
            }
            catch (DomainValidationException ex)
            {
                _view.ShowError(ex.Message);
            }

            _view.DungManHinh();
        }
    }

    public void LapKeHoachVon()
    {
        var khv = _view.NhapKeHoachVonMoi();

        var duAn = _duAnRepo.GetById(khv.MaDuAn)
            ?? throw new DomainValidationException($"Dự án '{khv.MaDuAn}' không tồn tại.");

        bool trungNam = _khvRepo.GetAll().Any(k =>
            string.Equals(k.MaDuAn, khv.MaDuAn, StringComparison.OrdinalIgnoreCase)
            && k.Nam == khv.Nam);
        if (trungNam)
            throw new DuLieuTrungLapException("Kế hoạch vốn (Dự án - Năm)", $"{khv.MaDuAn} - {khv.Nam}");

        decimal tongPhanBo = _khvRepo.GetAll()
            .Where(k => string.Equals(k.MaDuAn, khv.MaDuAn, StringComparison.OrdinalIgnoreCase))
            .Sum(k => k.SoVonPhanBo);

        if (tongPhanBo + khv.SoVonPhanBo > duAn.TongVonDuToan)
            throw new VuotHanMucVonException(
                $"Tổng vốn phân bổ ({tongPhanBo + khv.SoVonPhanBo:N0}) vượt tổng vốn dự toán của dự án ({duAn.TongVonDuToan:N0}).");

        _khvRepo.Add(khv);
        _view.ShowMessage("Đã lập kế hoạch vốn năm.");
    }

    public void SuaKeHoachVon()
    {
        string ma = _view.NhapMa("Mã kế hoạch vốn cần sửa");
        var khv = _khvRepo.GetById(ma)
            ?? throw new DomainValidationException($"Không tìm thấy kế hoạch vốn '{ma}'.");

        _view.NhapThongTinSuaKeHoachVon(khv);

        var duAn = _duAnRepo.GetById(khv.MaDuAn)
            ?? throw new DomainValidationException($"Dự án '{khv.MaDuAn}' không tồn tại.");

        decimal daGiaiNgan = _gnRepo.GetAll()
            .Where(g => string.Equals(g.MaKeHoachVon, khv.Id, StringComparison.OrdinalIgnoreCase)
                        && g.TrangThai != TrangThaiGiaiNgan.GiaoDichLoi)
            .Sum(g => g.SoTienGiaiNgan);

        if (khv.SoVonPhanBo < daGiaiNgan)
            throw new VuotHanMucVonException(
                $"Số vốn phân bổ mới ({khv.SoVonPhanBo:N0}) nhỏ hơn số tiền đã giải ngân ({daGiaiNgan:N0}).");

        decimal cacNamKhac = _khvRepo.GetAll()
            .Where(k => string.Equals(k.MaDuAn, khv.MaDuAn, StringComparison.OrdinalIgnoreCase)
                        && !string.Equals(k.Id, khv.Id, StringComparison.OrdinalIgnoreCase))
            .Sum(k => k.SoVonPhanBo);

        if (cacNamKhac + khv.SoVonPhanBo > duAn.TongVonDuToan)
            throw new VuotHanMucVonException(
                $"Tổng vốn phân bổ ({cacNamKhac + khv.SoVonPhanBo:N0}) vượt tổng vốn dự toán của dự án ({duAn.TongVonDuToan:N0}).");

        _khvRepo.Update(khv);
        _view.ShowMessage("Đã cập nhật kế hoạch vốn.");
    }

    public void XoaKeHoachVon()
    {
        string ma = _view.NhapMa("Mã kế hoạch vốn cần xóa");
        var khv = _khvRepo.GetById(ma)
            ?? throw new DomainValidationException($"Không tìm thấy kế hoạch vốn '{ma}'.");

        bool coGiaiNgan = _gnRepo.GetAll()
            .Any(g => string.Equals(g.MaKeHoachVon, ma, StringComparison.OrdinalIgnoreCase));
        if (coGiaiNgan)
            throw new DomainValidationException($"Không thể xóa kế hoạch vốn '{ma}' vì đã có đợt giải ngân.");

        if (!_view.XacNhan($"Xác nhận xóa kế hoạch vốn '{khv.Id}' (năm {khv.Nam})?"))
        {
            _view.ShowMessage("Đã hủy thao tác xóa.");
            return;
        }

        _khvRepo.Delete(ma);
        _view.ShowMessage("Đã xóa kế hoạch vốn.");
    }

    public void TaoGiaiNgan()
    {
        var gn = _view.NhapGiaiNganMoi();

        var hd = _hdRepo.GetById(gn.MaHopDong)
            ?? throw new DomainValidationException($"Hợp đồng '{gn.MaHopDong}' không tồn tại.");

        var duAn = _duAnRepo.GetById(hd.MaDuAn)
            ?? throw new DomainValidationException($"Dự án '{hd.MaDuAn}' không tồn tại.");

        if (duAn.TrangThai is not (TrangThaiDuAn.PheDuyet or TrangThaiDuAn.DangThucHien))
            throw new DuAnKhongHopLeException(
                $"Dự án đang ở trạng thái {duAn.TrangThai}, không thể thực hiện giải ngân.");

        var khv = _khvRepo.GetById(gn.MaKeHoachVon)
            ?? throw new DomainValidationException($"Kế hoạch vốn '{gn.MaKeHoachVon}' không tồn tại.");

        if (!string.Equals(khv.MaDuAn, hd.MaDuAn, StringComparison.OrdinalIgnoreCase))
            throw new DomainValidationException(
                $"Kế hoạch vốn '{khv.Id}' không thuộc dự án '{hd.MaDuAn}' của hợp đồng.");

        if (gn.NgayGiaiNgan < hd.NgayKy || gn.NgayGiaiNgan > hd.NgayHetHan)
            throw new HopDongHetHanException(
                $"Ngày giải ngân ({gn.NgayGiaiNgan:dd/MM/yyyy}) nằm ngoài thời hạn hợp đồng ({hd.NgayKy:dd/MM/yyyy} - {hd.NgayHetHan:dd/MM/yyyy}).");

        var maHangMucCuaHd = _hmRepo.GetAll()
            .Where(h => string.Equals(h.MaHopDong, hd.Id, StringComparison.OrdinalIgnoreCase))
            .Select(h => h.Id)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        bool coNghiemThuDat = _ntRepo.GetAll().Any(nt =>
            maHangMucCuaHd.Contains(nt.MaHangMuc) && nt.KetQua == KetQuaNghiemThu.Dat);

        if (!coNghiemThuDat)
            throw new ChuaNghiemThuDatException(
                $"Hợp đồng '{hd.Id}' chưa có hạng mục nào được nghiệm thu đạt yêu cầu.");

        decimal daGiaiNganHd = _gnRepo.GetAll()
            .Where(g => string.Equals(g.MaHopDong, hd.Id, StringComparison.OrdinalIgnoreCase)
                        && g.TrangThai != TrangThaiGiaiNgan.GiaoDichLoi)
            .Sum(g => g.SoTienGiaiNgan);

        decimal conLaiHd = hd.GiaTriHopDong - daGiaiNganHd;
        if (gn.SoTienGiaiNgan > conLaiHd)
            throw new VuotHanMucVonException(
                $"Số tiền giải ngân ({gn.SoTienGiaiNgan:N0}) vượt giá trị còn lại của hợp đồng ({conLaiHd:N0}).");

        decimal daGiaiNganKhv = _gnRepo.GetAll()
            .Where(g => string.Equals(g.MaKeHoachVon, khv.Id, StringComparison.OrdinalIgnoreCase)
                        && g.TrangThai != TrangThaiGiaiNgan.GiaoDichLoi)
            .Sum(g => g.SoTienGiaiNgan);

        decimal conLaiKhv = khv.SoVonPhanBo - daGiaiNganKhv;
        if (gn.SoTienGiaiNgan > conLaiKhv)
            throw new VuotHanMucVonException(
                $"Số tiền giải ngân ({gn.SoTienGiaiNgan:N0}) vượt hạn mức khả dụng của kế hoạch vốn ({conLaiKhv:N0}).");

        _gnRepo.Add(gn);
        _view.ShowMessage("Đã ghi nhận đợt giải ngân.");
    }

    public void CapNhatTrangThaiGiaiNgan()
    {
        string ma = _view.NhapMa("Mã giải ngân cần cập nhật");
        var gn = _gnRepo.GetById(ma)
            ?? throw new DomainValidationException($"Không tìm thấy đợt giải ngân '{ma}'.");

        gn.TrangThai = _view.ChonTrangThaiGiaiNgan(gn.TrangThai);
        _gnRepo.Update(gn);
        _view.ShowMessage("Đã cập nhật trạng thái giải ngân.");
    }
}
