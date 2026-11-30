using HeThongQuanLyDuAn.Exceptions;
using HeThongQuanLyDuAn.Interfaces;
using HeThongQuanLyDuAn.Views;

namespace HeThongQuanLyDuAn.Controllers;

public class BaoCaoController
{
    private readonly BaoCaoView _view;
    private readonly IBaoCaoService _baoCaoService;

    public BaoCaoController(BaoCaoView view, IBaoCaoService baoCaoService)
    {
        _view = view;
        _baoCaoService = baoCaoService;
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
                    case 1:
                        _view.HienThiBaoCao("Thống kê vốn theo chủ đầu tư", _baoCaoService.ThongKeVonChuDauTu());
                        break;
                    case 2:
                        _view.HienThiBaoCao("Hạng mục nghiệm thu không đạt", _baoCaoService.DanhSachHangMucKhongDat());
                        break;
                    case 3:
                        _view.HienThiBaoCao("Thống kê giải ngân theo quý", _baoCaoService.ThongKeGiaiNganTheoQuy());
                        break;
                    case 4:
                        _view.HienThiBaoCao("Tỷ lệ hoàn thành theo nhà thầu", _baoCaoService.TyLeHoanThanhNhaThau());
                        break;
                    case 5:
                        _view.HienThiBaoCao("Tiến độ giải ngân dự án", _baoCaoService.TienDoGiaiNganDuAn());
                        break;
                    case 6:
                        _view.HienThiBaoCao("Cảnh báo hợp đồng quá hạn", _baoCaoService.CanhBaoHopDongQuaHan());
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
}
