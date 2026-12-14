using HeThongQuanLyDuAn.Enums;
using HeThongQuanLyDuAn.Exceptions;
using HeThongQuanLyDuAn.Interfaces;
using HeThongQuanLyDuAn.Models;
using HeThongQuanLyDuAn.Views;

namespace HeThongQuanLyDuAn.Controllers;

public class HopDongController
{
    private readonly HopDongView _view;
    private readonly IRepository<HopDong> _hdRepo;
    private readonly IRepository<DuAn> _duAnRepo;
    private readonly IRepository<NhaThau> _ntRepo;
    private readonly IRepository<HangMuc> _hmRepo;
    private readonly IRepository<GiaiNgan> _gnRepo;

    public HopDongController(
        HopDongView view,
        IRepository<HopDong> hdRepo,
        IRepository<DuAn> duAnRepo,
        IRepository<NhaThau> ntRepo,
        IRepository<HangMuc> hmRepo,
        IRepository<GiaiNgan> gnRepo)
    {
        _view = view;
        _hdRepo = hdRepo;
        _duAnRepo = duAnRepo;
        _ntRepo = ntRepo;
        _hmRepo = hmRepo;
        _gnRepo = gnRepo;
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
                    case 1: ThemHopDong(); break;
                    case 2: SuaHopDong(); break;
                    case 3: XoaHopDong(); break;
                    case 4: TimKiemHopDong(); break;
                    case 5: _view.HienThiDanhSachHopDong(_hdRepo.GetAll()); break;
                    case 6: KiemTraHetHan(); break;
                }
            }
            catch (DomainValidationException ex)
            {
                _view.ShowError(ex.Message);
            }

            _view.DungManHinh();
        }
    }

    public void ThemHopDong()
    {
        HienThiThamChieuDuAn();
        HienThiThamChieuNhaThau();
        HienThiThamChieuHopDong("Danh sách hợp đồng hiện có (tránh trùng mã)");

        var hd = _view.NhapHopDongMoi();

        var duAn = _duAnRepo.GetById(hd.MaDuAn)
            ?? throw new DomainValidationException($"Dự án '{hd.MaDuAn}' không tồn tại.");

        if (duAn.TrangThai is not (TrangThaiDuAn.PheDuyet or TrangThaiDuAn.DangThucHien))
            throw new DuAnKhongHopLeException(
                $"Dự án đang ở trạng thái {duAn.TrangThai}, chỉ được ký hợp đồng khi dự án đã phê duyệt hoặc đang thực hiện.");

        if (_ntRepo.GetById(hd.MaNhaThau) == null)
            throw new DomainValidationException($"Nhà thầu '{hd.MaNhaThau}' không tồn tại.");

        decimal daKy = _hdRepo.GetAll()
            .Where(h => string.Equals(h.MaDuAn, hd.MaDuAn, StringComparison.OrdinalIgnoreCase))
            .Sum(h => h.GiaTriHopDong);

        if (daKy + hd.GiaTriHopDong > duAn.TongVonDuToan)
            throw new DomainValidationException(
                $"Tổng giá trị hợp đồng ({daKy + hd.GiaTriHopDong:N0}) vượt tổng vốn dự toán của dự án ({duAn.TongVonDuToan:N0}).");

        _hdRepo.Add(hd);
        _view.ShowMessage("Đã ký và lưu hợp đồng.");
    }

    public void SuaHopDong()
    {
        HienThiThamChieuHopDong("Danh sách hợp đồng hiện có");
        string ma = _view.NhapMa("Mã hợp đồng cần sửa");
        var hd = _hdRepo.GetById(ma)
            ?? throw new DomainValidationException($"Không tìm thấy hợp đồng '{ma}'.");

        _view.HienThiChiTietHopDong(hd);
        HienThiThamChieuDuAn();
        HienThiThamChieuNhaThau();
        _view.NhapThongTinSua(hd);

        var duAn = _duAnRepo.GetById(hd.MaDuAn)
            ?? throw new DomainValidationException($"Dự án '{hd.MaDuAn}' không tồn tại.");

        if (duAn.TrangThai is TrangThaiDuAn.HoanThanh or TrangThaiDuAn.DongDuAn)
            throw new DuAnKhongHopLeException(
                "Dự án đã hoàn thành hoặc đã đóng, không được chỉnh sửa hợp đồng.");

        if (_ntRepo.GetById(hd.MaNhaThau) == null)
            throw new DomainValidationException($"Nhà thầu '{hd.MaNhaThau}' không tồn tại.");

        decimal cacHopDongKhac = _hdRepo.GetAll()
            .Where(h => string.Equals(h.MaDuAn, hd.MaDuAn, StringComparison.OrdinalIgnoreCase)
                        && !string.Equals(h.Id, hd.Id, StringComparison.OrdinalIgnoreCase))
            .Sum(h => h.GiaTriHopDong);

        if (cacHopDongKhac + hd.GiaTriHopDong > duAn.TongVonDuToan)
            throw new DomainValidationException(
                $"Tổng giá trị hợp đồng ({cacHopDongKhac + hd.GiaTriHopDong:N0}) vượt tổng vốn dự toán của dự án ({duAn.TongVonDuToan:N0}).");

        _hdRepo.Update(hd);
        _view.ShowMessage("Đã cập nhật hợp đồng.");
    }

    public void XoaHopDong()
    {
        HienThiThamChieuHopDong("Danh sách hợp đồng hiện có");
        string ma = _view.NhapMa("Mã hợp đồng cần xóa");
        var hd = _hdRepo.GetById(ma)
            ?? throw new DomainValidationException($"Không tìm thấy hợp đồng '{ma}'.");

        if (_hmRepo.GetAll().Any(h => string.Equals(h.MaHopDong, hd.Id, StringComparison.OrdinalIgnoreCase)))
            throw new DomainValidationException(
                "Không thể xóa hợp đồng vì vẫn còn hạng mục thi công tham chiếu (RB-7).");

        if (_gnRepo.GetAll().Any(g => string.Equals(g.MaHopDong, hd.Id, StringComparison.OrdinalIgnoreCase)))
            throw new DomainValidationException(
                "Không thể xóa hợp đồng vì vẫn còn đợt giải ngân tham chiếu (RB-7).");

        if (!_view.XacNhan($"Xóa hợp đồng '{hd.TenHopDong}'?"))
        {
            _view.ShowMessage("Đã hủy thao tác xóa.");
            return;
        }

        _hdRepo.Delete(hd.Id);
        _view.ShowMessage("Đã xóa hợp đồng.");
    }

    public void TimKiemHopDong()
    {
        int tieuChi = _view.ChonTieuChiTimKiem();
        if (tieuChi == 0) return;

        var tatCa = _hdRepo.GetAll();
        List<HopDong> ketQua;

        switch (tieuChi)
        {
            case 1:
            {
                HienThiThamChieuHopDong("Danh sách hợp đồng hiện có");
                string ma = _view.NhapTuKhoa("Mã hợp đồng");
                ketQua = tatCa.Where(h =>
                    string.Equals(h.Id, ma, StringComparison.OrdinalIgnoreCase)).ToList();
                break;
            }
            case 2:
            {
                HienThiThamChieuDuAn();
                string maDuAn = _view.NhapTuKhoa("Mã dự án");
                ketQua = tatCa.Where(h =>
                    string.Equals(h.MaDuAn, maDuAn, StringComparison.OrdinalIgnoreCase)).ToList();
                break;
            }
            default:
            {
                HienThiThamChieuNhaThau();
                string maNhaThau = _view.NhapTuKhoa("Mã nhà thầu");
                ketQua = tatCa.Where(h =>
                    string.Equals(h.MaNhaThau, maNhaThau, StringComparison.OrdinalIgnoreCase)).ToList();
                break;
            }
        }

        _view.HienThiDanhSachHopDong(ketQua);
    }

    public void KiemTraHetHan()
    {
        const int soNgayCanhBao = 30; 

        var homNay = DateTime.Today;
        var canhBao = _hdRepo.GetAll()
            .Where(h => h.NgayHetHan.Date <= homNay.AddDays(soNgayCanhBao))
            .OrderBy(h => h.NgayHetHan)
            .ToList();

        if (canhBao.Count == 0)
        {
            _view.ShowMessage("Không có hợp đồng nào đã hết hạn hoặc sắp hết hạn.");
            return;
        }

        _view.HienThiDanhSachCanhBao(canhBao, homNay);
    }

    private void HienThiThamChieuDuAn()
    {
        var allHd = _hdRepo.GetAll();
        var rows = _duAnRepo.GetAll()
            .Select(d =>
            {
                decimal daKy = allHd
                    .Where(h => string.Equals(h.MaDuAn, d.Id, StringComparison.OrdinalIgnoreCase))
                    .Sum(h => h.GiaTriHopDong);
                return new[]
                {
                    d.Id,
                    d.TenDuAn,
                    d.TrangThai.ToString(),
                    $"{d.TongVonDuToan:N0}",
                    $"{d.TongVonDuToan - daKy:N0}"
                };
            })
            .ToList();
        _view.HienThiBangThamChieu(
            "Danh sách dự án (kèm hạn mức còn lại có thể ký HĐ)",
            ["Mã DA", "Tên dự án", "Trạng thái", "Tổng vốn", "Còn lại"],
            rows);
    }

    private void HienThiThamChieuNhaThau()
    {
        var rows = _ntRepo.GetAll()
            .Select(n => new[] { n.Id, n.TenDoiTac, n.LinhVuc })
            .ToList();
        _view.HienThiBangThamChieu("Danh sách nhà thầu", ["Mã NT", "Tên nhà thầu", "Lĩnh vực"], rows);
    }

    private void HienThiThamChieuHopDong(string tieuDe)
    {
        var rows = _hdRepo.GetAll()
            .Select(h => new[]
            {
                h.Id,
                h.MaDuAn,
                h.MaNhaThau,
                h.TenHopDong,
                $"{h.GiaTriHopDong:N0}",
                $"{h.NgayKy:dd/MM/yyyy} - {h.NgayHetHan:dd/MM/yyyy}"
            })
            .ToList();
        _view.HienThiBangThamChieu(
            tieuDe,
            ["Mã HĐ", "Mã DA", "Mã NT", "Tên hợp đồng", "Giá trị", "Thời hạn"],
            rows);
    }
}