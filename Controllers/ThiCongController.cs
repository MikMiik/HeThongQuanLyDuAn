using HeThongQuanLyDuAn.Enums;
using HeThongQuanLyDuAn.Exceptions;
using HeThongQuanLyDuAn.Interfaces;
using HeThongQuanLyDuAn.Models;
using HeThongQuanLyDuAn.Views;

namespace HeThongQuanLyDuAn.Controllers;

public class ThiCongController
{
    private readonly ThiCongView _view;
    private readonly IRepository<HangMuc> _hmRepo;
    private readonly IRepository<NhatKy> _nkRepo;
    private readonly IRepository<NghiemThu> _ntRepo;
    private readonly IRepository<HopDong> _hdRepo;
    private readonly IRepository<DuAn> _duAnRepo;

    public ThiCongController(
        ThiCongView view,
        IRepository<HangMuc> hmRepo,
        IRepository<NhatKy> nkRepo,
        IRepository<NghiemThu> ntRepo,
        IRepository<HopDong> hdRepo,
        IRepository<DuAn> duAnRepo)
    {
        _view = view;
        _hmRepo = hmRepo;
        _nkRepo = nkRepo;
        _ntRepo = ntRepo;
        _hdRepo = hdRepo;
        _duAnRepo = duAnRepo;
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
                    case 1: ThemHangMuc(); break;
                    case 2: SuaHangMuc(); break;
                    case 3: XoaHangMuc(); break;
                    case 4: _view.HienThiDanhSachHangMuc(_hmRepo.GetAll()); break;
                    case 5: GhiNhatKy(); break;
                    case 6: XemNhatKyTheoHangMuc(); break;
                    case 7: LapNghiemThu(); break;
                    case 8: _view.HienThiDanhSachNghiemThu(_ntRepo.GetAll()); break;
                }
            }
            catch (DomainValidationException ex)
            {
                _view.ShowError(ex.Message);
            }

            _view.DungManHinh();
        }
    }

    public void ThemHangMuc()
    {
        var hm = _view.NhapHangMucMoi();

        var (hd, duAn) = LayHopDongVaDuAn(hm.MaHopDong);
        KiemTraDuAnChoPhepThiCong(duAn);

        decimal tongHangMuc = _hmRepo.GetAll()
            .Where(h => string.Equals(h.MaHopDong, hd.Id, StringComparison.OrdinalIgnoreCase))
            .Sum(h => h.ThanhTien);

        if (tongHangMuc + hm.ThanhTien > hd.GiaTriHopDong)
            throw new DomainValidationException(
                $"Tổng thành tiền hạng mục ({tongHangMuc + hm.ThanhTien:N0}) vượt giá trị hợp đồng ({hd.GiaTriHopDong:N0}).");

        _hmRepo.Add(hm);
        _view.ShowMessage("Đã thêm hạng mục thi công.");
    }

    public void SuaHangMuc()
    {
        string ma = _view.NhapMa("Mã hạng mục cần sửa");
        var hm = _hmRepo.GetById(ma)
            ?? throw new DomainValidationException($"Không tìm thấy hạng mục '{ma}'.");

        _view.HienThiChiTietHangMuc(hm);
        _view.NhapThongTinSuaHangMuc(hm);

        var (hd, duAn) = LayHopDongVaDuAn(hm.MaHopDong);
        if (duAn.TrangThai is TrangThaiDuAn.HoanThanh or TrangThaiDuAn.DongDuAn)
            throw new DuAnKhongHopLeException("Dự án đã hoàn thành hoặc đã đóng, không được sửa hạng mục.");

        decimal cacHangMucKhac = _hmRepo.GetAll()
            .Where(h => string.Equals(h.MaHopDong, hd.Id, StringComparison.OrdinalIgnoreCase)
                        && !string.Equals(h.Id, hm.Id, StringComparison.OrdinalIgnoreCase))
            .Sum(h => h.ThanhTien);

        if (cacHangMucKhac + hm.ThanhTien > hd.GiaTriHopDong)
            throw new DomainValidationException(
                $"Tổng thành tiền hạng mục ({cacHangMucKhac + hm.ThanhTien:N0}) vượt giá trị hợp đồng ({hd.GiaTriHopDong:N0}).");

        _hmRepo.Update(hm);
        _view.ShowMessage("Đã cập nhật hạng mục.");
    }

    public void XoaHangMuc()
    {
        string ma = _view.NhapMa("Mã hạng mục cần xóa");
        var hm = _hmRepo.GetById(ma)
            ?? throw new DomainValidationException($"Không tìm thấy hạng mục '{ma}'.");

        bool coNhatKy = _nkRepo.GetAll()
            .Any(n => string.Equals(n.MaHangMuc, ma, StringComparison.OrdinalIgnoreCase));
        if (coNhatKy)
            throw new DomainValidationException($"Không thể xóa hạng mục '{ma}' vì đã có nhật ký thi công.");

        bool coNghiemThu = _ntRepo.GetAll()
            .Any(n => string.Equals(n.MaHangMuc, ma, StringComparison.OrdinalIgnoreCase));
        if (coNghiemThu)
            throw new DomainValidationException($"Không thể xóa hạng mục '{ma}' vì đã có biên bản nghiệm thu.");

        if (!_view.XacNhan($"Xác nhận xóa hạng mục '{hm.TenHangMuc}' ({hm.Id})?"))
        {
            _view.ShowMessage("Đã hủy thao tác xóa.");
            return;
        }

        _hmRepo.Delete(ma);
        _view.ShowMessage("Đã xóa hạng mục.");
    }

    public void GhiNhatKy()
    {
        var nk = _view.NhapNhatKyMoi();

        var hm = _hmRepo.GetById(nk.MaHangMuc)
            ?? throw new DomainValidationException($"Hạng mục '{nk.MaHangMuc}' không tồn tại.");

        var (hd, duAn) = LayHopDongVaDuAn(hm.MaHopDong);
        KiemTraDuAnChoPhepThiCong(duAn);

        if (nk.NgayGhi < hd.NgayKy || nk.NgayGhi > hd.NgayHetHan)
            throw new HopDongHetHanException(
                $"Ngày ghi nhật ký ({nk.NgayGhi:dd/MM/yyyy}) nằm ngoài thời hạn hợp đồng ({hd.NgayKy:dd/MM/yyyy} - {hd.NgayHetHan:dd/MM/yyyy}).");

        _nkRepo.Add(nk);

        if (hm.TrangThai == TrangThaiHangMuc.ChuaThiCong)
        {
            hm.TrangThai = TrangThaiHangMuc.DangThiCong;
            _hmRepo.Update(hm);
        }

        _view.ShowMessage("Đã ghi nhật ký thi công.");
    }

    public void XemNhatKyTheoHangMuc()
    {
        string ma = _view.NhapMa("Mã hạng mục");
        var ds = _nkRepo.GetAll()
            .Where(n => string.Equals(n.MaHangMuc, ma, StringComparison.OrdinalIgnoreCase))
            .OrderBy(n => n.NgayGhi)
            .ToList();

        _view.HienThiDanhSachNhatKy(ds);
    }

    public void LapNghiemThu()
    {
        var nt = _view.NhapNghiemThuMoi();

        var hm = _hmRepo.GetById(nt.MaHangMuc)
            ?? throw new DomainValidationException($"Hạng mục '{nt.MaHangMuc}' không tồn tại.");

        var (hd, duAn) = LayHopDongVaDuAn(hm.MaHopDong);
        KiemTraDuAnChoPhepThiCong(duAn);

        if (nt.NgayNghiemThu < hd.NgayKy || nt.NgayNghiemThu > hd.NgayHetHan)
            throw new HopDongHetHanException(
                $"Ngày nghiệm thu ({nt.NgayNghiemThu:dd/MM/yyyy}) nằm ngoài thời hạn hợp đồng ({hd.NgayKy:dd/MM/yyyy} - {hd.NgayHetHan:dd/MM/yyyy}).");

        decimal daNghiemThuDat = _ntRepo.GetAll()
            .Where(x => string.Equals(x.MaHangMuc, hm.Id, StringComparison.OrdinalIgnoreCase)
                        && x.KetQua == KetQuaNghiemThu.Dat)
            .Sum(x => x.KhoiLuongNT);

        if (nt.KetQua == KetQuaNghiemThu.Dat && daNghiemThuDat + nt.KhoiLuongNT > hm.KhoiLuongDuToan)
            throw new DomainValidationException(
                $"Tổng khối lượng nghiệm thu đạt ({daNghiemThuDat + nt.KhoiLuongNT:N2}) vượt khối lượng dự toán ({hm.KhoiLuongDuToan:N2}).");

        _ntRepo.Add(nt);

        if (nt.KetQua == KetQuaNghiemThu.Dat && daNghiemThuDat + nt.KhoiLuongNT >= hm.KhoiLuongDuToan)
        {
            hm.TrangThai = TrangThaiHangMuc.HoanThanh;
            _hmRepo.Update(hm);
        }

        _view.ShowMessage("Đã lưu biên bản nghiệm thu.");
    }

    private (HopDong hd, DuAn duAn) LayHopDongVaDuAn(string maHopDong)
    {
        var hd = _hdRepo.GetById(maHopDong)
            ?? throw new DomainValidationException($"Hợp đồng '{maHopDong}' không tồn tại.");

        var duAn = _duAnRepo.GetById(hd.MaDuAn)
            ?? throw new DomainValidationException($"Dự án '{hd.MaDuAn}' của hợp đồng không tồn tại.");

        return (hd, duAn);
    }

    private static void KiemTraDuAnChoPhepThiCong(DuAn duAn)
    {
        if (duAn.TrangThai is not (TrangThaiDuAn.PheDuyet or TrangThaiDuAn.DangThucHien))
            throw new DuAnKhongHopLeException(
                $"Dự án đang ở trạng thái {duAn.TrangThai}, không thể phát sinh thi công hoặc nghiệm thu.");
    }
}
