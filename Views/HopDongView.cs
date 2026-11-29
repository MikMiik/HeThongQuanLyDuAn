using System.Globalization;
using HeThongQuanLyDuAn.Models;

namespace HeThongQuanLyDuAn.Views;

public class HopDongView : BaseConsoleView
{

    public override void ShowMenu()
    {
        ShowTitle("Quản lý hợp đồng");
        Console.WriteLine("1. Thêm hợp đồng");
        Console.WriteLine("2. Sửa hợp đồng");
        Console.WriteLine("3. Xóa hợp đồng");
        Console.WriteLine("4. Tìm kiếm hợp đồng");
        Console.WriteLine("5. Xem danh sách hợp đồng");
        Console.WriteLine("6. Kiểm tra hợp đồng hết hạn / sắp hết hạn");
        Console.WriteLine("0. Quay lại");
    }

    public int ChonChucNang() => ReadMenuChoice(0, 6);

    public int ChonTieuChiTimKiem()
    {
        Console.WriteLine("Tìm kiếm theo:");
        Console.WriteLine("1. Mã hợp đồng");
        Console.WriteLine("2. Mã dự án");
        Console.WriteLine("3. Mã nhà thầu");
        Console.WriteLine("0. Hủy");
        return ReadMenuChoice(0, 3, "Chọn tiêu chí");
    }


    public HopDong NhapHopDongMoi()
    {
        var hd = new HopDong();
        hd.Id = ReadString("Mã hợp đồng");
        hd.TenHopDong = ReadString("Tên hợp đồng");
        hd.MaDuAn = ReadString("Mã dự án");
        hd.MaNhaThau = ReadString("Mã nhà thầu trúng thầu");
        hd.GiaTriHopDong = ReadDecimal("Giá trị hợp đồng (VNĐ)");
        hd.NgayKy = ReadDate("Ngày ký");
        hd.NgayHetHan = ReadDate("Ngày hết hạn");
        return hd;
    }

    public void NhapThongTinSua(HopDong hd)
    {
        hd.TenHopDong = ReadStringOrKeep("Tên hợp đồng", hd.TenHopDong);
        hd.MaDuAn = ReadStringOrKeep("Mã dự án", hd.MaDuAn);
        hd.MaNhaThau = ReadStringOrKeep("Mã nhà thầu", hd.MaNhaThau);
        hd.GiaTriHopDong = ReadDecimalOrKeep("Giá trị hợp đồng", hd.GiaTriHopDong);
        hd.NgayKy = ReadDateOrKeep("Ngày ký", hd.NgayKy);
        hd.NgayHetHan = ReadDateOrKeep("Ngày hết hạn", hd.NgayHetHan);
    }

    public string NhapMa(string prompt) => ReadString(prompt);

    public string NhapTuKhoa(string prompt) => ReadString(prompt);

    public bool XacNhan(string prompt) => Confirm(prompt);


    public void DungManHinh() => Pause();

    public void HienThiChiTietHopDong(HopDong hd)
    {
        ShowTitle("Chi tiết hợp đồng");
        Console.WriteLine($"Mã hợp đồng   : {hd.Id}");
        Console.WriteLine($"Tên hợp đồng  : {hd.TenHopDong}");
        Console.WriteLine($"Dự án         : {hd.MaDuAn}");
        Console.WriteLine($"Nhà thầu      : {hd.MaNhaThau}");
        Console.WriteLine($"Giá trị       : {FormatMoney(hd.GiaTriHopDong)} VNĐ");
        Console.WriteLine($"Thời hạn      : {FormatDate(hd.NgayKy)} - {FormatDate(hd.NgayHetHan)}");
    }

    public void HienThiDanhSachHopDong(List<HopDong> danhSach)
    {
        string[] headers = { "Mã", "Tên hợp đồng", "Dự án", "Nhà thầu", "Giá trị", "Ngày ký", "Ngày hết hạn" };

        var rows = danhSach.Select(h => new[]
        {
            h.Id, h.TenHopDong, h.MaDuAn, h.MaNhaThau,
            FormatMoney(h.GiaTriHopDong), FormatDate(h.NgayKy), FormatDate(h.NgayHetHan)
        }).ToList();

        ShowTable(headers, rows);
    }

    public void HienThiDanhSachCanhBao(List<HopDong> danhSach, DateTime homNay)
    {
        string[] headers = { "Mã", "Tên hợp đồng", "Dự án", "Nhà thầu", "Ngày hết hạn", "Tình trạng" };

        var rows = danhSach.Select(h =>
        {
            int conLai = (h.NgayHetHan.Date - homNay.Date).Days;
            string tinhTrang = conLai < 0 ? $"Đã hết hạn {-conLai} ngày" : $"Còn {conLai} ngày";

            return new[]
            {
                h.Id, h.TenHopDong, h.MaDuAn, h.MaNhaThau, FormatDate(h.NgayHetHan), tinhTrang
            };
        }).ToList();

        ShowWarning("Danh sách hợp đồng cần chú ý:");
        ShowTable(headers, rows);
    }

    private static string FormatDate(DateTime date) =>
        date.ToString(DateFormat, CultureInfo.InvariantCulture);

    private static string FormatMoney(decimal value) =>
        value.ToString("N0", CultureInfo.InvariantCulture);

    private string ReadStringOrKeep(string prompt, string current)
    {
        string s = ReadString($"{prompt} [{current}] (Enter để giữ nguyên)", allowEmpty: true);
        return s.Length == 0 ? current : s;
    }

    private DateTime ReadDateOrKeep(string prompt, DateTime current)
    {
        while (true)
        {
            string s = ReadString(
                $"{prompt} [{FormatDate(current)}] (Enter để giữ nguyên)", allowEmpty: true);
            if (s.Length == 0) return current;

            if (DateTime.TryParseExact(s, DateFormat, CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime d))
                return d;

            ShowError($"Ngày không hợp lệ. Định dạng đúng: {DateFormat}.");
        }
    }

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