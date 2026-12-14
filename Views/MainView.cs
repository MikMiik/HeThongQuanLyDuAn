using HeThongQuanLyDuAn.Enums;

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

    public VaiTroHeThong? ChonVaiTro()
    {
        ShowTitle("Chọn vai trò làm việc");
        Console.WriteLine("1. Lãnh đạo");
        Console.WriteLine("2. Trưởng phòng");
        Console.WriteLine("3. Cán bộ dự án");
        Console.WriteLine("4. Thành viên");
        Console.WriteLine("0. Thoát chương trình");
        int chon = ReadMenuChoice(0, 4, "Chọn vai trò");
        return chon == 0 ? null : (VaiTroHeThong)chon;
    }

    public void ShowMenu(VaiTroHeThong vaiTro)
    {
        switch (vaiTro)
        {
            case VaiTroHeThong.LanhDao:
                ShowTitle("Menu chính - Vai trò: Lãnh đạo");
                Console.WriteLine("1. Phê duyệt / chuyển trạng thái dự án");
                Console.WriteLine("2. Quản lý phòng ban, thành viên & phân bổ nhân sự");
                Console.WriteLine("3. Báo cáo & thống kê tổng hợp");
                Console.WriteLine("4. Đổi vai trò");
                Console.WriteLine("0. Thoát chương trình");
                break;

            case VaiTroHeThong.TruongPhong:
                ShowTitle("Menu chính - Vai trò: Trưởng phòng");
                Console.WriteLine("1. Quản lý dự án & đối tác (Chủ đầu tư, Nhà thầu)");
                Console.WriteLine("2. Quản lý hợp đồng");
                Console.WriteLine("3. Lập kế hoạch vốn năm");
                Console.WriteLine("4. Sửa kế hoạch vốn năm");
                Console.WriteLine("5. Xóa kế hoạch vốn năm");
                Console.WriteLine("6. Báo cáo & thống kê");
                Console.WriteLine("7. Đổi vai trò");
                Console.WriteLine("0. Thoát chương trình");
                break;

            case VaiTroHeThong.CanBoDuAn:
                ShowTitle("Menu chính - Vai trò: Cán bộ dự án");
                Console.WriteLine("1. Thêm hạng mục hợp đồng");
                Console.WriteLine("2. Nghiệm thu hạng mục thi công");
                Console.WriteLine("3. Ghi nhận giải ngân");
                Console.WriteLine("4. Cập nhật trạng thái giải ngân");
                Console.WriteLine("5. Tra cứu dự án");
                Console.WriteLine("6. Tra cứu hợp đồng");
                Console.WriteLine("7. Đổi vai trò");
                Console.WriteLine("0. Thoát chương trình");
                break;

            case VaiTroHeThong.ThanhVien:
                ShowTitle("Menu chính - Vai trò: Thành viên");
                Console.WriteLine("1. Ghi nhật ký thi công hiện trường");
                Console.WriteLine("2. Xem nhật ký thi công theo hạng mục");
                Console.WriteLine("3. Cập nhật tiến độ / trạng thái hạng mục");
                Console.WriteLine("4. Đổi vai trò");
                Console.WriteLine("0. Thoát chương trình");
                break;
        }
    }

    public int ChonChucNang() => ReadMenuChoice(0, 6);

    public int ChonChucNang(VaiTroHeThong vaiTro) => vaiTro switch
    {
        VaiTroHeThong.LanhDao => ReadMenuChoice(0, 4),
        VaiTroHeThong.TruongPhong => ReadMenuChoice(0, 7),
        VaiTroHeThong.CanBoDuAn => ReadMenuChoice(0, 7),
        VaiTroHeThong.ThanhVien => ReadMenuChoice(0, 4),
        _ => 0
    };

    public void DungManHinh() => Pause();
}
