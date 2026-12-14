using HeThongQuanLyDuAn.Enums;
using HeThongQuanLyDuAn.Exceptions;
using HeThongQuanLyDuAn.Interfaces;
using HeThongQuanLyDuAn.Models;
using HeThongQuanLyDuAn.Views;
using static HeThongQuanLyDuAn.Enums.TrangThaiDuAn;

namespace HeThongQuanLyDuAn.Controllers;

public class DuAnController
{
    private static readonly Dictionary<TrangThaiDuAn, TrangThaiDuAn[]> LuongChuyen = new()
    {
        [ChuanBi] = [DeXuat],
        [DeXuat] = [LapKeHoach],
        [LapKeHoach] = [PheDuyet],
        [PheDuyet] = [DangThucHien],
        [DangThucHien] = [TamDung, HoanThanh],
        [TamDung] = [DangThucHien],
        [HoanThanh] = [DongDuAn],
        [DongDuAn] = []
    };

    private readonly DuAnView _view;
    private readonly IRepository<DuAn> _duAnRepo;
    private readonly IRepository<ChuDauTu> _cdtRepo;
    private readonly IRepository<NhaThau> _ntRepo;
    private readonly IRepository<PhongBan> _pbRepo;
    private readonly IRepository<PhanBo> _phanBoRepo;
    private readonly IRepository<HopDong> _hdRepo;
    private readonly IRepository<KeHoachVon> _khvRepo;

    public DuAnController(
        DuAnView view,
        IRepository<DuAn> duAnRepo,
        IRepository<ChuDauTu> cdtRepo,
        IRepository<NhaThau> ntRepo,
        IRepository<PhongBan> pbRepo,
        IRepository<PhanBo> phanBoRepo,
        IRepository<HopDong> hdRepo,
        IRepository<KeHoachVon> khvRepo)
    {
        _view = view;
        _duAnRepo = duAnRepo;
        _cdtRepo = cdtRepo;
        _ntRepo = ntRepo;
        _pbRepo = pbRepo;
        _phanBoRepo = phanBoRepo;
        _hdRepo = hdRepo;
        _khvRepo = khvRepo;
    }


    public void XuLyMenu()
    {
        while (true)
        {
            _view.ShowMenu();
            int chon = _view.ChonChucNang();
            if (chon == 0) return;

            switch (chon)
            {
                case 1: QuanLyDoiTac(); break;
                case 2: ThucHien(ThemDuAn); break;
                case 3: ThucHien(SuaDuAn); break;
                case 4: ThucHien(XoaDuAn); break;
                case 5: ThucHien(TimKiemDuAn); break;
                case 6: ThucHien(XemDanhSach); break;
            }
        }
    }

    public void QuanLyDoiTac()
    {
        while (true)
        {
            _view.ShowDoiTacMenu();
            int chon = _view.ChonChucNangDoiTac();
            if (chon == 0) return;

            switch (chon)
            {
                case 1: ThucHien(ThemChuDauTu); break;
                case 2: ThucHien(ThemNhaThau); break;
                case 3: ThucHien(() => _view.HienThiDanhSachChuDauTu(_cdtRepo.GetAll())); break;
                case 4: ThucHien(() => _view.HienThiDanhSachNhaThau(_ntRepo.GetAll())); break;
                case 5: ThucHien(XoaChuDauTu); break;
                case 6: ThucHien(XoaNhaThau); break;
            }
        }
    }

    public void ThemDuAn()
    {
        HienThiThamChieuChuDauTu();
        HienThiThamChieuPhongBan();
        HienThiThamChieuDuAn("Danh sách dự án hiện có (tránh trùng mã)");

        var duAn = _view.NhapDuAnMoi();
        duAn.TrangThai = DeXuat;
        KiemTraThamChieu(duAn);
        _duAnRepo.Add(duAn);
        _view.ShowMessage("Đã thêm dự án ở trạng thái Đề xuất.");
    }

    public void SuaDuAn()
    {
        HienThiThamChieuDuAn("Danh sách dự án hiện có");
        var duAn = LayDuAn(_view.NhapMa("Mã dự án cần sửa"));

        if (duAn.TrangThai is HoanThanh or DongDuAn)
            throw new DuAnKhongHopLeException("Dự án đã hoàn thành hoặc đã đóng, không được chỉnh sửa.");

        _view.HienThiChiTietDuAn(duAn);
        HienThiThamChieuChuDauTu();
        HienThiThamChieuPhongBan();
        _view.NhapThongTinSua(duAn);
        KiemTraThamChieu(duAn);
        _duAnRepo.Update(duAn);
        _view.ShowMessage("Đã cập nhật dự án.");
    }

    public void XoaDuAn()
    {
        HienThiThamChieuDuAn("Danh sách dự án hiện có");
        var duAn = LayDuAn(_view.NhapMa("Mã dự án cần xóa"));

        if (_hdRepo.GetAll().Any(h => SameId(h.MaDuAn, duAn.Id)))
            throw new DomainValidationException(
                "Không thể xóa dự án vì vẫn còn hợp đồng tham chiếu (RB-7).");

        if (_khvRepo.GetAll().Any(k => SameId(k.MaDuAn, duAn.Id)))
            throw new DomainValidationException(
                "Không thể xóa dự án vì vẫn còn kế hoạch vốn tham chiếu (RB-7).");

        if (_phanBoRepo.GetAll().Any(p => SameId(p.MaDuAn, duAn.Id)))
            throw new DomainValidationException(
                "Không thể xóa dự án vì vẫn còn nhân sự được phân bổ (RB-7).");

        if (!_view.XacNhan($"Xóa dự án '{duAn.TenDuAn}'?"))
        {
            _view.ShowMessage("Đã hủy thao tác xóa.");
            return;
        }

        _duAnRepo.Delete(duAn.Id);
        _view.ShowMessage("Đã xóa dự án.");
    }

    public void TimKiemDuAn()
    {
        int tieuChi = _view.ChonTieuChiTimKiem();
        if (tieuChi == 0) return;

        var tatCa = _duAnRepo.GetAll();
        List<DuAn> ketQua;

        switch (tieuChi)
        {
            case 1:
                HienThiThamChieuDuAn("Danh sách dự án hiện có");
                string ma = _view.NhapTuKhoa("Mã dự án");
                ketQua = tatCa.Where(d => SameId(d.Id, ma)).ToList();
                break;
            case 2:
                string ten = _view.NhapTuKhoa("Tên dự án (một phần)");
                ketQua = tatCa.Where(d =>
                    d.TenDuAn.Contains(ten, StringComparison.OrdinalIgnoreCase)).ToList();
                break;
            case 3:
                HienThiThamChieuChuDauTu();
                string maCdt = _view.NhapTuKhoa("Mã chủ đầu tư");
                ketQua = tatCa.Where(d => SameId(d.MaChuDauTu, maCdt)).ToList();
                break;
            case 4:
                var trangThai = DocTrangThai(_view.NhapTuKhoa(
                    "Trạng thái (ChuanBi, DeXuat, LapKeHoach, PheDuyet, DangThucHien, TamDung, HoanThanh, DongDuAn)"));
                ketQua = tatCa.Where(d => d.TrangThai == trangThai).ToList();
                break;
            default:
                int nam = _view.NhapNam();
                ketQua = tatCa.Where(d => d.NgayBatDau.Year <= nam && nam <= d.NgayKetThuc.Year).ToList();
                break;
        }

        _view.HienThiDanhSachDuAn(ketQua);
    }

    public void PheDuyetDuAn()
    {
        HienThiThamChieuDuAn("Danh sách dự án hiện có");
        var duAn = LayDuAn(_view.NhapMa("Mã dự án cần chuyển trạng thái"));
        var cacBuocTiep = LuongChuyen[duAn.TrangThai];

        if (cacBuocTiep.Length == 0)
            throw new DuAnKhongHopLeException("Dự án đã đóng, không thể chuyển trạng thái nữa.");

        _view.ShowMessage($"Trạng thái hiện tại: {duAn.TrangThai}");
        _view.ShowMessage($"Có thể chuyển sang: {string.Join(", ", cacBuocTiep)}");

        var moi = DocTrangThai(_view.NhapTuKhoa("Trạng thái mới"));

        if (!cacBuocTiep.Contains(moi))
            throw new DuAnKhongHopLeException(
                $"Không thể chuyển từ {duAn.TrangThai} sang {moi}. Phải đi đúng trình tự vòng đời (RB-2).");


        duAn.TrangThai = moi;
        _duAnRepo.Update(duAn);
        _view.ShowMessage($"Đã chuyển dự án sang trạng thái {moi}.");
    }

    private void ThucHien(Action hanhDong)
    {
        try
        {
            hanhDong();
        }
        catch (DomainValidationException ex)
        {
            _view.ShowError(ex.Message);
        }
        _view.DungManHinh();
    }

    private void XemDanhSach()
    {
        _view.HienThiDanhSachDuAn(_duAnRepo.GetAll());
    }

    private void ThemChuDauTu()
    {
        HienThiThamChieuChuDauTu();
        var moi = _view.NhapChuDauTu();
        KiemTraTrungMaSoThue(_cdtRepo.GetAll(), moi.MaSoThue);
        _cdtRepo.Add(moi);
        _view.ShowMessage("Đã thêm chủ đầu tư.");
    }

    private void ThemNhaThau()
    {
        HienThiThamChieuNhaThau();
        var moi = _view.NhapNhaThau();
        KiemTraTrungMaSoThue(_ntRepo.GetAll(), moi.MaSoThue);
        _ntRepo.Add(moi);
        _view.ShowMessage("Đã thêm nhà thầu.");
    }

    private void XoaChuDauTu()
    {
        HienThiThamChieuChuDauTu();
        string ma = _view.NhapMa("Mã chủ đầu tư cần xóa");

        if (_duAnRepo.GetAll().Any(d => SameId(d.MaChuDauTu, ma)))
            throw new DomainValidationException(
                "Không thể xóa chủ đầu tư vì vẫn còn dự án tham chiếu (RB-7).");

        if (!_cdtRepo.Delete(ma))
            throw new DomainValidationException($"Không tìm thấy chủ đầu tư có mã '{ma}'.");

        _view.ShowMessage("Đã xóa chủ đầu tư.");
    }

    private void XoaNhaThau()
    {
        HienThiThamChieuNhaThau();
        string ma = _view.NhapMa("Mã nhà thầu cần xóa");

        if (_hdRepo.GetAll().Any(h => SameId(h.MaNhaThau, ma)))
            throw new DomainValidationException(
                "Không thể xóa nhà thầu vì vẫn còn hợp đồng tham chiếu (RB-7).");

        if (!_ntRepo.Delete(ma))
            throw new DomainValidationException($"Không tìm thấy nhà thầu có mã '{ma}'.");

        _view.ShowMessage("Đã xóa nhà thầu.");
    }

    private void HienThiThamChieuDuAn(string tieuDe)
    {
        var rows = _duAnRepo.GetAll()
            .Select(d => new[]
            {
                d.Id,
                d.TenDuAn,
                d.TrangThai.ToString(),
                $"{d.NgayBatDau:dd/MM/yyyy} - {d.NgayKetThuc:dd/MM/yyyy}",
                $"{d.TongVonDuToan:N0}"
            })
            .ToList();
        _view.HienThiBangThamChieu(tieuDe, ["Mã DA", "Tên dự án", "Trạng thái", "Thời gian", "Tổng vốn"], rows);
    }

    private void HienThiThamChieuChuDauTu()
    {
        var rows = _cdtRepo.GetAll()
            .Select(c => new[] { c.Id, c.TenDoiTac, c.MaSoThue })
            .ToList();
        _view.HienThiBangThamChieu("Danh sách chủ đầu tư", ["Mã CĐT", "Tên chủ đầu tư", "Mã số thuế"], rows);
    }

    private void HienThiThamChieuNhaThau()
    {
        var rows = _ntRepo.GetAll()
            .Select(n => new[] { n.Id, n.TenDoiTac, n.MaSoThue, n.LinhVuc })
            .ToList();
        _view.HienThiBangThamChieu("Danh sách nhà thầu", ["Mã NT", "Tên nhà thầu", "Mã số thuế", "Lĩnh vực"], rows);
    }

    private void HienThiThamChieuPhongBan()
    {
        var rows = _pbRepo.GetAll()
            .Select(p => new[] { p.Id, p.TenPhong })
            .ToList();
        _view.HienThiBangThamChieu("Danh sách phòng ban", ["Mã PB", "Tên phòng ban"], rows);
    }

    private DuAn LayDuAn(string ma)
    {
        return _duAnRepo.GetById(ma)
            ?? throw new DuAnKhongHopLeException($"Không tìm thấy dự án có mã '{ma}'.");
    }

    private void KiemTraThamChieu(DuAn duAn)
    {
        if (_cdtRepo.GetById(duAn.MaChuDauTu) == null)
            throw new DuAnKhongHopLeException($"Chủ đầu tư '{duAn.MaChuDauTu}' không tồn tại.");

        if (_pbRepo.GetById(duAn.MaPhong) == null)
            throw new DuAnKhongHopLeException($"Phòng ban '{duAn.MaPhong}' không tồn tại.");
    }

    private static void KiemTraTrungMaSoThue<T>(List<T> danhSach, string maSoThue) where T : DoiTac
    {
        if (danhSach.Any(d => string.Equals(d.MaSoThue, maSoThue.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new DuLieuTrungLapException("Mã số thuế", maSoThue);
    }

    private static TrangThaiDuAn DocTrangThai(string text)
    {
        if (Enum.TryParse(text.Trim(), ignoreCase: true, out TrangThaiDuAn t) && Enum.IsDefined(t))
            return t;

        throw new DuAnKhongHopLeException($"Trạng thái '{text}' không hợp lệ.");
    }

    private static bool SameId(string a, string b) =>
        string.Equals(a?.Trim(), b?.Trim(), StringComparison.OrdinalIgnoreCase);
}