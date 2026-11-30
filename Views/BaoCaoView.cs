using HeThongQuanLyDuAn.Interfaces;

namespace HeThongQuanLyDuAn.Views;

public class BaoCaoView : BaseConsoleView
{
    public override void ShowMenu()
    {
        ShowTitle("Báo cáo & thống kê");
        Console.WriteLine("1. Thống kê vốn theo chủ đầu tư");
        Console.WriteLine("2. Danh sách hạng mục nghiệm thu không đạt");
        Console.WriteLine("3. Thống kê giải ngân theo quý");
        Console.WriteLine("4. Tỷ lệ hoàn thành theo nhà thầu");
        Console.WriteLine("5. Tiến độ giải ngân theo dự án");
        Console.WriteLine("6. Cảnh báo hợp đồng quá hạn / sắp hết hạn");
        Console.WriteLine("0. Quay lại");
    }

    public int ChonChucNang() => ReadMenuChoice(0, 6);

    public void DungManHinh() => Pause();

    public void HienThiBaoCao(string tieuDe, BaoCaoBang bang)
    {
        ShowTitle(tieuDe);
        ShowTable(bang.Headers, bang.Rows);
    }
}
