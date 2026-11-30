namespace HeThongQuanLyDuAn.Views;

public class MainView : BaseConsoleView
{
    public override void ShowMenu()
    {
        ShowTitle("Hệ thống quản lý dự án đầu tư công");
        Console.WriteLine("1. Quản lý dự án & đối tác");
        Console.WriteLine("2. Quản lý nhân sự & phân bổ");
        Console.WriteLine("3. Quản lý hợp đồng");
        Console.WriteLine("4. Quản lý thi công & nghiệm thu");
        Console.WriteLine("5. Quản lý vốn & giải ngân");
        Console.WriteLine("6. Báo cáo & thống kê");
        Console.WriteLine("0. Thoát chương trình");
    }

    public int ChonChucNang() => ReadMenuChoice(0, 6);
}
