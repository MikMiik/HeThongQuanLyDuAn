using HeThongQuanLyDuAn.Enums;
using HeThongQuanLyDuAn.Exceptions;
using HeThongQuanLyDuAn.Views;

namespace HeThongQuanLyDuAn.Controllers;

public class MainController
{
    private readonly MainView _view;
    private readonly DuAnController _duAnCtrl;
    private readonly NhanSuController _nhanSuCtrl;
    private readonly HopDongController _hopDongCtrl;
    private readonly ThiCongController _thiCongCtrl;
    private readonly TaiChinhController _taiChinhCtrl;
    private readonly BaoCaoController _baoCaoCtrl;
    private VaiTroHeThong? _vaiTroHienTai;

    public MainController(
        MainView view,
        DuAnController duAnCtrl,
        NhanSuController nhanSuCtrl,
        HopDongController hopDongCtrl,
        ThiCongController thiCongCtrl,
        TaiChinhController taiChinhCtrl,
        BaoCaoController baoCaoCtrl)
    {
        _view = view;
        _duAnCtrl = duAnCtrl;
        _nhanSuCtrl = nhanSuCtrl;
        _hopDongCtrl = hopDongCtrl;
        _thiCongCtrl = thiCongCtrl;
        _taiChinhCtrl = taiChinhCtrl;
        _baoCaoCtrl = baoCaoCtrl;
    }

    public void Run()
    {
        while (true)
        {
            _vaiTroHienTai ??= _view.ChonVaiTro();
            if (_vaiTroHienTai is null)
            {
                _view.ShowMessage("Đã thoát chương trình.");
                return;
            }

            var vaiTro = _vaiTroHienTai.Value;
            _view.ShowMenu(vaiTro);
            int chon = _view.ChonChucNang(vaiTro);

            if (chon == 0)
            {
                _view.ShowMessage("Đã thoát chương trình.");
                return;
            }

            if (!XuLyTheoVaiTro(vaiTro, chon))
            {
                _vaiTroHienTai = null; // Đổi vai trò
            }
        }
    }

    private bool XuLyTheoVaiTro(VaiTroHeThong vaiTro, int chon)
    {
        switch (vaiTro)
        {
            case VaiTroHeThong.LanhDao:
                switch (chon)
                {
                    case 1: ThucThiAnToan(_duAnCtrl.PheDuyetDuAn); break;
                    case 2: _nhanSuCtrl.XuLyMenu(); break;
                    case 3: _baoCaoCtrl.XuLyMenu(); break;
                    case 4: return false;
                }
                break;

            case VaiTroHeThong.TruongPhong:
                switch (chon)
                {
                    case 1: _duAnCtrl.XuLyMenu(); break;
                    case 2: _hopDongCtrl.XuLyMenu(); break;
                    case 3: ThucThiAnToan(_taiChinhCtrl.LapKeHoachVon); break;
                    case 4: ThucThiAnToan(_taiChinhCtrl.SuaKeHoachVon); break;
                    case 5: ThucThiAnToan(_taiChinhCtrl.XoaKeHoachVon); break;
                    case 6: _baoCaoCtrl.XuLyMenu(); break;
                    case 7: return false;
                }
                break;

            case VaiTroHeThong.CanBoDuAn:
                switch (chon)
                {
                    case 1: ThucThiAnToan(_thiCongCtrl.ThemHangMuc); break;
                    case 2: ThucThiAnToan(_thiCongCtrl.LapNghiemThu); break;
                    case 3: ThucThiAnToan(_taiChinhCtrl.TaoGiaiNgan); break;
                    case 4: ThucThiAnToan(_taiChinhCtrl.CapNhatTrangThaiGiaiNgan); break;
                    case 5: ThucThiAnToan(_duAnCtrl.TimKiemDuAn); break;
                    case 6: ThucThiAnToan(_hopDongCtrl.TimKiemHopDong); break;
                    case 7: return false;
                }
                break;

            case VaiTroHeThong.ThanhVien:
                switch (chon)
                {
                    case 1: ThucThiAnToan(_thiCongCtrl.GhiNhatKy); break;
                    case 2: ThucThiAnToan(_thiCongCtrl.XemNhatKyTheoHangMuc); break;
                    case 3: ThucThiAnToan(_thiCongCtrl.SuaHangMuc); break;
                    case 4: return false;
                }
                break;
        }
        return true;
    }

    private void ThucThiAnToan(Action hanhDong)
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
}
