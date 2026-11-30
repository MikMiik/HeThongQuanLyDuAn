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
            _view.ShowMenu();
            int chon = _view.ChonChucNang();
            switch (chon)
            {
                case 1: _duAnCtrl.XuLyMenu(); break;
                case 2: _nhanSuCtrl.XuLyMenu(); break;
                case 3: _hopDongCtrl.XuLyMenu(); break;
                case 4: _thiCongCtrl.XuLyMenu(); break;
                case 5: _taiChinhCtrl.XuLyMenu(); break;
                case 6: _baoCaoCtrl.XuLyMenu(); break;
                case 0:
                    _view.ShowMessage("Đã thoát chương trình.");
                    return;
            }
        }
    }
}
