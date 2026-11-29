using System.Globalization;
using HeThongQuanLyDuAn.Enums;
using HeThongQuanLyDuAn.Models;

namespace HeThongQuanLyDuAn.Views;


public class NhanSuView : BaseConsoleView
{

    public override void ShowMenu()
    {
        ShowTitle("Quản lý nhân sự");
        Console.WriteLine("1. Quản lý phòng ban");
        Console.WriteLine("2. Quản lý thành viên");
        Console.WriteLine("3. Phân bổ nhân sự vào dự án");
        Console.WriteLine("0. Quay lại");
    }

    public int ChonChucNang() => ReadMenuChoice(0, 3);

    public void ShowCrudMenu(string doiTuong)
    {
        ShowTitle($"Quản lý {doiTuong}");
        Console.WriteLine($"1. Thêm {doiTuong}");
        Console.WriteLine($"2. Sửa {doiTuong}");
        Console.WriteLine($"3. Xóa {doiTuong}");
        Console.WriteLine($"4. Xem danh sách {doiTuong}");
        Console.WriteLine("0. Quay lại");
    }

    public int ChonChucNangCrud() => ReadMenuChoice(0, 4);

    public void ShowPhanBoMenu()
    {
        ShowTitle("Phân bổ nhân sự");
        Console.WriteLine("1. Phân bổ thành viên vào dự án");
        Console.WriteLine("2. Xem nhân sự của một dự án");
        Console.WriteLine("0. Quay lại");
    }

    public int ChonChucNangPhanBo() => ReadMenuChoice(0, 2);

    public PhongBan NhapPhongBan()
    {
        var pb = new PhongBan();
        pb.Id = ReadString("Mã phòng ban");
        pb.TenPhong = ReadString("Tên phòng ban");
        pb.TruongPhongId = ReadString("Mã trưởng phòng (có thể để trống)", allowEmpty: true);
        return pb;
    }

    public void NhapThongTinSuaPhongBan(PhongBan pb)
    {
        pb.TenPhong = ReadStringOrKeep("Tên phòng ban", pb.TenPhong);
        pb.TruongPhongId = ReadStringOrKeep("Mã trưởng phòng", pb.TruongPhongId);
    }

    public ThanhVien NhapThanhVien()
    {
        var tv = new ThanhVien();
        tv.Id = ReadString("Mã thành viên");
        tv.HoTen = ReadString("Họ tên");
        tv.SoDienThoai = ReadString("Số điện thoại");
        tv.MaPhongBan = ReadString("Mã phòng ban trực thuộc");
        return tv;
    }

    public void NhapThongTinSuaThanhVien(ThanhVien tv)
    {
        tv.HoTen = ReadStringOrKeep("Họ tên", tv.HoTen);
        tv.SoDienThoai = ReadStringOrKeep("Số điện thoại", tv.SoDienThoai);
        tv.MaPhongBan = ReadStringOrKeep("Mã phòng ban", tv.MaPhongBan);
    }

    public PhanBo NhapPhanBo()
    {
        var pb = new PhanBo();
        pb.Id = ReadString("Mã phân bổ");
        pb.MaDuAn = ReadString("Mã dự án");
        pb.MaThanhVien = ReadString("Mã thành viên");
        pb.VaiTro = ReadVaiTro();
        pb.NgayBatDau = ReadDate("Ngày bắt đầu tham gia");
        return pb;
    }

    public string NhapMa(string prompt) => ReadString(prompt);

    public void DungManHinh() => Pause();

    public void HienThiDanhSachPhongBan(List<PhongBan> danhSach)
    {
        string[] headers = { "Mã", "Tên phòng ban", "Trưởng phòng" };

        var rows = danhSach.Select(p => new[]
        {
            p.Id, p.TenPhong, p.TruongPhongId
        }).ToList();

        ShowTable(headers, rows);
    }

    public void HienThiDanhSachThanhVien(List<ThanhVien> danhSach)
    {
        string[] headers = { "Mã", "Họ tên", "Điện thoại", "Phòng ban" };

        var rows = danhSach.Select(t => new[]
        {
            t.Id, t.HoTen, t.SoDienThoai, t.MaPhongBan
        }).ToList();

        ShowTable(headers, rows);
    }

    public void HienThiDanhSachPhanBo(List<PhanBo> danhSach)
    {
        string[] headers = { "Mã", "Dự án", "Thành viên", "Vai trò", "Ngày bắt đầu" };

        var rows = danhSach.Select(p => new[]
        {
            p.Id, p.MaDuAn, p.MaThanhVien, p.VaiTro.ToString(), FormatDate(p.NgayBatDau)
        }).ToList();

        ShowTable(headers, rows);
    }

    private static string FormatDate(DateTime date) =>
        date.ToString(DateFormat, CultureInfo.InvariantCulture);

    private string ReadStringOrKeep(string prompt, string current)
    {
        string s = ReadString($"{prompt} [{current}] (Enter để giữ nguyên)", allowEmpty: true);
        return s.Length == 0 ? current : s;
    }

    private VaiTroPhanBo ReadVaiTro()
    {
        var cacVaiTro = Enum.GetValues<VaiTroPhanBo>();

        while (true)
        {
            Console.WriteLine("Vai trò:");
            for (int i = 0; i < cacVaiTro.Length; i++)
                Console.WriteLine($"{i + 1}. {cacVaiTro[i]}");

            int chon = ReadInt("Chọn vai trò");
            if (chon >= 1 && chon <= cacVaiTro.Length)
                return cacVaiTro[chon - 1];

            ShowError("Vai trò không hợp lệ.");
        }
    }
}