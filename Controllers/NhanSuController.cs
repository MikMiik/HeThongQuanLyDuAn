using HeThongQuanLyDuAn.Exceptions;
using HeThongQuanLyDuAn.Interfaces;
using HeThongQuanLyDuAn.Models;
using HeThongQuanLyDuAn.Views;

namespace HeThongQuanLyDuAn.Controllers;

public class NhanSuController
{
    private readonly NhanSuView _view;
    private readonly IRepository<PhongBan> _pbRepo;
    private readonly IRepository<ThanhVien> _tvRepo;
    private readonly IRepository<PhanBo> _pbDuAnRepo;
    private readonly IRepository<DuAn> _duAnRepo;

    public NhanSuController(
        NhanSuView view,
        IRepository<PhongBan> pbRepo,
        IRepository<ThanhVien> tvRepo,
        IRepository<PhanBo> pbDuAnRepo,
        IRepository<DuAn> duAnRepo)
    {
        _view = view;
        _pbRepo = pbRepo;
        _tvRepo = tvRepo;
        _pbDuAnRepo = pbDuAnRepo;
        _duAnRepo = duAnRepo;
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
                case 1: QuanLyPhongBan(); break;
                case 2: QuanLyThanhVien(); break;
                case 3: PhanBoNhanSu(); break;
            }
        }
    }

    public void QuanLyPhongBan()
    {
        while (true)
        {
            _view.ShowCrudMenu("phòng ban");
            int chon = _view.ChonChucNangCrud();
            if (chon == 0) return;

            try
            {
                switch (chon)
                {
                    case 1:
                    {
                        HienThiThamChieuPhongBan();
                        HienThiThamChieuThanhVien();
                        var moi = _view.NhapPhongBan();

                        if (moi.TruongPhongId.Length > 0 && _tvRepo.GetById(moi.TruongPhongId) == null)
                            throw new DomainValidationException(
                                $"Thành viên '{moi.TruongPhongId}' không tồn tại.");

                        _pbRepo.Add(moi);
                        _view.ShowMessage("Đã thêm phòng ban.");
                        break;
                    }
                    case 2:
                    {
                        HienThiThamChieuPhongBan();
                        string ma = _view.NhapMa("Mã phòng ban cần sửa");
                        var pb = _pbRepo.GetById(ma)
                            ?? throw new DomainValidationException($"Không tìm thấy phòng ban '{ma}'.");

                        HienThiThamChieuThanhVien();
                        _view.NhapThongTinSuaPhongBan(pb);

                        if (pb.TruongPhongId.Length > 0 && _tvRepo.GetById(pb.TruongPhongId) == null)
                            throw new DomainValidationException(
                                $"Thành viên '{pb.TruongPhongId}' không tồn tại.");

                        _pbRepo.Update(pb);
                        _view.ShowMessage("Đã cập nhật phòng ban.");
                        break;
                    }
                    case 3:
                    {
                        HienThiThamChieuPhongBan();
                        string ma = _view.NhapMa("Mã phòng ban cần xóa");

        
                        if (_tvRepo.GetAll().Any(t =>
                                string.Equals(t.MaPhongBan, ma, StringComparison.OrdinalIgnoreCase)))
                            throw new DomainValidationException(
                                "Không thể xóa phòng ban vì vẫn còn thành viên trực thuộc (RB-7).");

                        if (_duAnRepo.GetAll().Any(d =>
                                string.Equals(d.MaPhong, ma, StringComparison.OrdinalIgnoreCase)))
                            throw new DomainValidationException(
                                "Không thể xóa phòng ban vì vẫn còn dự án trực thuộc (RB-7).");

                    

                        if (!_pbRepo.Delete(ma))
                            throw new DomainValidationException($"Không tìm thấy phòng ban '{ma}'.");

                        _view.ShowMessage("Đã xóa phòng ban.");
                        break;
                    }
                    case 4:
                        _view.HienThiDanhSachPhongBan(_pbRepo.GetAll());
                        break;
                }
            }
            catch (DomainValidationException ex)
            {
      
                _view.ShowError(ex.Message);
            }

            _view.DungManHinh();
        }
    }

    public void QuanLyThanhVien()
    {
        while (true)
        {
            _view.ShowCrudMenu("thành viên");
            int chon = _view.ChonChucNangCrud();
            if (chon == 0) return;

            try
            {
                switch (chon)
                {
                    case 1:
                    {
                        HienThiThamChieuPhongBan();
                        HienThiThamChieuThanhVien();
                        var moi = _view.NhapThanhVien();

                        if (_pbRepo.GetById(moi.MaPhongBan) == null)
                            throw new DomainValidationException(
                                $"Phòng ban '{moi.MaPhongBan}' không tồn tại.");

                        _tvRepo.Add(moi);
                        _view.ShowMessage("Đã thêm thành viên.");
                        break;
                    }
                    case 2:
                    {
                        HienThiThamChieuThanhVien();
                        string ma = _view.NhapMa("Mã thành viên cần sửa");
                        var tv = _tvRepo.GetById(ma)
                            ?? throw new DomainValidationException($"Không tìm thấy thành viên '{ma}'.");

                        HienThiThamChieuPhongBan();
                        _view.NhapThongTinSuaThanhVien(tv);

                        if (_pbRepo.GetById(tv.MaPhongBan) == null)
                            throw new DomainValidationException(
                                $"Phòng ban '{tv.MaPhongBan}' không tồn tại.");

                        _tvRepo.Update(tv);
                        _view.ShowMessage("Đã cập nhật thành viên.");
                        break;
                    }
                    case 3:
                    {
                        HienThiThamChieuThanhVien();
                        string ma = _view.NhapMa("Mã thành viên cần xóa");

                        if (_pbDuAnRepo.GetAll().Any(p =>
                                string.Equals(p.MaThanhVien, ma, StringComparison.OrdinalIgnoreCase)))
                            throw new DomainValidationException(
                                "Không thể xóa thành viên vì vẫn còn bản ghi phân bổ vào dự án (RB-7).");

                        if (_pbRepo.GetAll().Any(pb =>
                                string.Equals(pb.TruongPhongId, ma, StringComparison.OrdinalIgnoreCase)))
                            throw new DomainValidationException(
                                "Không thể xóa thành viên vì đang giữ chức vụ trưởng phòng (RB-7).");

                        if (!_tvRepo.Delete(ma))
                            throw new DomainValidationException($"Không tìm thấy thành viên '{ma}'.");

                        _view.ShowMessage("Đã xóa thành viên.");
                        break;
                    }
                    case 4:
                        _view.HienThiDanhSachThanhVien(_tvRepo.GetAll());
                        break;
                }
            }
            catch (DomainValidationException ex)
            {
                _view.ShowError(ex.Message);
            }

            _view.DungManHinh();
        }
    }

    public void PhanBoNhanSu()
    {
        while (true)
        {
            _view.ShowPhanBoMenu();
            int chon = _view.ChonChucNangPhanBo();
            if (chon == 0) return;

            try
            {
                switch (chon)
                {
                    case 1:
                    {
                        HienThiThamChieuDuAn();
                        HienThiThamChieuThanhVien();
                        HienThiThamChieuPhanBo();
                        var moi = _view.NhapPhanBo();

                        if (_duAnRepo.GetById(moi.MaDuAn) == null)
                            throw new DomainValidationException(
                                $"Dự án '{moi.MaDuAn}' không tồn tại.");

                        if (_tvRepo.GetById(moi.MaThanhVien) == null)
                            throw new DomainValidationException(
                                $"Thành viên '{moi.MaThanhVien}' không tồn tại.");

                    
                        bool trung = _pbDuAnRepo.GetAll().Any(p =>
                            string.Equals(p.MaDuAn, moi.MaDuAn, StringComparison.OrdinalIgnoreCase)
                            && string.Equals(p.MaThanhVien, moi.MaThanhVien, StringComparison.OrdinalIgnoreCase)
                            && p.VaiTro == moi.VaiTro);

                        if (trung)
                            throw new DuLieuTrungLapException(
                                "Phân bổ", $"{moi.MaThanhVien} - {moi.VaiTro} - {moi.MaDuAn}");

                        _pbDuAnRepo.Add(moi);
                        _view.ShowMessage("Đã phân bổ thành viên vào dự án.");
                        break;
                    }
                    case 2:
                    {
                        HienThiThamChieuDuAn();
                        string maDuAn = _view.NhapMa("Mã dự án");
                        var ketQua = _pbDuAnRepo.GetAll().Where(p =>
                            string.Equals(p.MaDuAn, maDuAn, StringComparison.OrdinalIgnoreCase)).ToList();

                        _view.HienThiDanhSachPhanBo(ketQua);
                        break;
                    }
                }
            }
            catch (DomainValidationException ex)
            {
                _view.ShowError(ex.Message);
            }

            _view.DungManHinh();
        }
    }

    private void HienThiThamChieuPhongBan()
    {
        var rows = _pbRepo.GetAll()
            .Select(p => new[] { p.Id, p.TenPhong, string.IsNullOrWhiteSpace(p.TruongPhongId) ? "(Chưa gán)" : p.TruongPhongId })
            .ToList();
        _view.HienThiBangThamChieu("Danh sách phòng ban", ["Mã PB", "Tên phòng ban", "Trưởng phòng"], rows);
    }

    private void HienThiThamChieuThanhVien()
    {
        var rows = _tvRepo.GetAll()
            .Select(t => new[] { t.Id, t.HoTen, t.MaPhongBan, t.SoDienThoai })
            .ToList();
        _view.HienThiBangThamChieu("Danh sách thành viên", ["Mã TV", "Họ tên", "Mã PB", "Điện thoại"], rows);
    }

    private void HienThiThamChieuDuAn()
    {
        var rows = _duAnRepo.GetAll()
            .Select(d => new[] { d.Id, d.TenDuAn, d.TrangThai.ToString() })
            .ToList();
        _view.HienThiBangThamChieu("Danh sách dự án", ["Mã DA", "Tên dự án", "Trạng thái"], rows);
    }

    private void HienThiThamChieuPhanBo()
    {
        var rows = _pbDuAnRepo.GetAll()
            .Select(p => new[] { p.Id, p.MaDuAn, p.MaThanhVien, p.VaiTro.ToString(), $"{p.NgayBatDau:dd/MM/yyyy}" })
            .ToList();
        _view.HienThiBangThamChieu("Danh sách phân bổ hiện có", ["Mã PBổ", "Mã DA", "Mã TV", "Vai trò", "Ngày BĐ"], rows);
    }
}