using System.Globalization;
using HeThongQuanLyDuAn.Enums;
using HeThongQuanLyDuAn.Models;

namespace HeThongQuanLyDuAn.Views;

public class TaiChinhView : BaseConsoleView
{
    public override void ShowMenu()
    {
        ShowTitle("Quản lý vốn & giải ngân");
        Console.WriteLine("1. Lập kế hoạch vốn năm");
        Console.WriteLine("2. Sửa kế hoạch vốn");
        Console.WriteLine("3. Xóa kế hoạch vốn");
        Console.WriteLine("4. Xem danh sách kế hoạch vốn");
        Console.WriteLine("5. Tạo đợt giải ngân");
        Console.WriteLine("6. Cập nhật trạng thái giải ngân");
        Console.WriteLine("7. Xem danh sách giải ngân");
        Console.WriteLine("0. Quay lại");
    }

    public int ChonChucNang() => ReadMenuChoice(0, 7);

    public KeHoachVon NhapKeHoachVonMoi()
    {
        var khv = new KeHoachVon();
        khv.Id = ReadString("Mã kế hoạch vốn");
        khv.MaDuAn = ReadString("Mã dự án");
        khv.Nam = ReadInt("Năm kế hoạch");
        khv.SoVonPhanBo = ReadDecimal("Số vốn phân bổ (VNĐ)");
        return khv;
    }

    public void NhapThongTinSuaKeHoachVon(KeHoachVon khv)
    {
        khv.SoVonPhanBo = ReadDecimalOrKeep("Số vốn phân bổ (VNĐ)", khv.SoVonPhanBo);
    }

    public GiaiNgan NhapGiaiNganMoi()
    {
        var gn = new GiaiNgan();
        gn.Id = ReadString("Mã giải ngân");
        gn.MaHopDong = ReadString("Mã hợp đồng");
        gn.MaKeHoachVon = ReadString("Mã kế hoạch vốn");
        gn.SoTienGiaiNgan = ReadDecimal("Số tiền giải ngân (VNĐ)");
        gn.NgayGiaiNgan = ReadDate("Ngày giải ngân");

        Console.WriteLine("Phương thức thanh toán: 1. Chuyển khoản Kho bạc  2. Chuyển khoản liên ngân hàng");
        int pt = ReadMenuChoice(1, 2, "Chọn phương thức");
        gn.PhuongThucTT = pt == 1
            ? PhuongThucThanhToan.ChuyenKhoanKhoBac
            : PhuongThucThanhToan.ChuyenKhoanLienNganHang;

        gn.TrangThai = TrangThaiGiaiNgan.ThanhCong;
        gn.NoiDung = ReadString("Nội dung giải ngân", allowEmpty: true);
        return gn;
    }

    public TrangThaiGiaiNgan ChonTrangThaiGiaiNgan(TrangThaiGiaiNgan hienTai)
    {
        Console.WriteLine($"Trạng thái hiện tại: {hienTai}");
        Console.WriteLine("1. DangXuLy  2. ThanhCong  3. GiaoDichLoi  0. Giữ nguyên");
        int chon = ReadMenuChoice(0, 3, "Chọn trạng thái");
        return chon switch
        {
            1 => TrangThaiGiaiNgan.DangXuLy,
            2 => TrangThaiGiaiNgan.ThanhCong,
            3 => TrangThaiGiaiNgan.GiaoDichLoi,
            _ => hienTai
        };
    }

    public string NhapMa(string prompt) => ReadString(prompt);

    public bool XacNhan(string prompt) => Confirm(prompt);

    public void DungManHinh() => Pause();

    public void HienThiDanhSachKeHoachVon(List<KeHoachVon> danhSach)
    {
        string[] headers = { "Mã KHV", "Mã dự án", "Năm", "Số vốn phân bổ" };

        var rows = danhSach.Select(k => new[]
        {
            k.Id, k.MaDuAn, k.Nam.ToString(), FormatMoney(k.SoVonPhanBo)
        }).ToList();

        ShowTable(headers, rows);
    }

    public void HienThiDanhSachGiaiNgan(List<GiaiNgan> danhSach)
    {
        string[] headers = { "Mã GN", "Hợp đồng", "KH vốn", "Số tiền", "Ngày GN", "Phương thức", "Trạng thái" };

        var rows = danhSach.Select(g => new[]
        {
            g.Id, g.MaHopDong, g.MaKeHoachVon,
            FormatMoney(g.SoTienGiaiNgan),
            FormatDate(g.NgayGiaiNgan),
            g.PhuongThucTT.ToString(),
            g.TrangThai.ToString()
        }).ToList();

        ShowTable(headers, rows);
    }

    private static string FormatDate(DateTime date) =>
        date.ToString(DateFormat, CultureInfo.InvariantCulture);

    private static string FormatMoney(decimal value) =>
        value.ToString("N0", CultureInfo.InvariantCulture);

    private decimal ReadDecimalOrKeep(string prompt, decimal current)
    {
        while (true)
        {
            string s = ReadString(
                $"{prompt} [{FormatMoney(current)}] (Enter để giữ nguyên)", allowEmpty: true);
            if (s.Length == 0) return current;

            s = s.Replace(",", "").Replace(" ", "");
            if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal v))
                return v;

            ShowError("Vui lòng nhập một số hợp lệ.");
        }
    }
}
