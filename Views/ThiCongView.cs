using System.Globalization;
using HeThongQuanLyDuAn.Enums;
using HeThongQuanLyDuAn.Models;

namespace HeThongQuanLyDuAn.Views;

public class ThiCongView : BaseConsoleView
{
    public override void ShowMenu()
    {
        ShowTitle("Quản lý thi công & nghiệm thu");
        Console.WriteLine("1. Thêm hạng mục thi công");
        Console.WriteLine("2. Sửa hạng mục thi công");
        Console.WriteLine("3. Xóa hạng mục thi công");
        Console.WriteLine("4. Xem danh sách hạng mục");
        Console.WriteLine("5. Ghi nhật ký thi công");
        Console.WriteLine("6. Xem nhật ký theo hạng mục");
        Console.WriteLine("7. Lập biên bản nghiệm thu");
        Console.WriteLine("8. Xem danh sách nghiệm thu");
        Console.WriteLine("0. Quay lại");
    }

    public int ChonChucNang() => ReadMenuChoice(0, 8);

    public HangMuc NhapHangMucMoi()
    {
        var hm = new HangMuc();
        hm.Id = ReadString("Mã hạng mục");
        hm.MaHopDong = ReadString("Mã hợp đồng");
        hm.TenHangMuc = ReadString("Tên hạng mục");
        hm.KhoiLuongDuToan = ReadDecimal("Khối lượng dự toán");
        hm.DonGiaDuToan = ReadDecimal("Đơn giá dự toán (VNĐ)");
        hm.TrangThai = TrangThaiHangMuc.ChuaThiCong;
        return hm;
    }

    public void NhapThongTinSuaHangMuc(HangMuc hm)
    {
        hm.TenHangMuc = ReadStringOrKeep("Tên hạng mục", hm.TenHangMuc);
        hm.KhoiLuongDuToan = ReadDecimalOrKeep("Khối lượng dự toán", hm.KhoiLuongDuToan);
        hm.DonGiaDuToan = ReadDecimalOrKeep("Đơn giá dự toán", hm.DonGiaDuToan);
        hm.TrangThai = ChonTrangThaiHangMuc(hm.TrangThai);
    }

    public TrangThaiHangMuc ChonTrangThaiHangMuc(TrangThaiHangMuc hienTai)
    {
        Console.WriteLine($"Trạng thái hiện tại: {hienTai}");
        Console.WriteLine("1. ChuaThiCong  2. DangThiCong  3. TamDung  4. HoanThanh  0. Giữ nguyên");
        int chon = ReadMenuChoice(0, 4, "Chọn trạng thái");
        return chon switch
        {
            1 => TrangThaiHangMuc.ChuaThiCong,
            2 => TrangThaiHangMuc.DangThiCong,
            3 => TrangThaiHangMuc.TamDung,
            4 => TrangThaiHangMuc.HoanThanh,
            _ => hienTai
        };
    }

    public NhatKy NhapNhatKyMoi()
    {
        var nk = new NhatKy();
        nk.Id = ReadString("Mã nhật ký");
        nk.MaHangMuc = ReadString("Mã hạng mục");
        nk.NgayGhi = ReadDate("Ngày ghi nhật ký");
        nk.NoiDung = ReadString("Nội dung thi công");
        return nk;
    }

    public NghiemThu NhapNghiemThuMoi()
    {
        var nt = new NghiemThu();
        nt.Id = ReadString("Mã nghiệm thu");
        nt.MaHangMuc = ReadString("Mã hạng mục");
        nt.NgayNghiemThu = ReadDate("Ngày nghiệm thu");
        nt.KhoiLuongNT = ReadDecimal("Khối lượng nghiệm thu");
        nt.HaoHut = ReadDecimal("Hao hụt");
        Console.WriteLine("Kết quả nghiệm thu: 1. Đạt  2. Không đạt");
        int kq = ReadMenuChoice(1, 2, "Chọn kết quả");
        nt.KetQua = kq == 1 ? KetQuaNghiemThu.Dat : KetQuaNghiemThu.KhongDat;
        nt.GhiChu = ReadString("Ghi chú", allowEmpty: true);
        return nt;
    }

    public string NhapMa(string prompt) => ReadString(prompt);

    public bool XacNhan(string prompt) => Confirm(prompt);

    public void DungManHinh() => Pause();

    public void HienThiChiTietHangMuc(HangMuc hm)
    {
        ShowTitle("Chi tiết hạng mục");
        Console.WriteLine($"Mã hạng mục : {hm.Id}");
        Console.WriteLine($"Hợp đồng    : {hm.MaHopDong}");
        Console.WriteLine($"Tên hạng mục: {hm.TenHangMuc}");
        Console.WriteLine($"Khối lượng  : {hm.KhoiLuongDuToan:N2}");
        Console.WriteLine($"Đơn giá     : {FormatMoney(hm.DonGiaDuToan)} VNĐ");
        Console.WriteLine($"Thành tiền  : {FormatMoney(hm.ThanhTien)} VNĐ");
        Console.WriteLine($"Trạng thái  : {hm.TrangThai}");
    }

    public void HienThiDanhSachHangMuc(List<HangMuc> danhSach)
    {
        string[] headers = { "Mã HM", "Hợp đồng", "Tên hạng mục", "KL dự toán", "Đơn giá", "Thành tiền", "Trạng thái" };

        var rows = danhSach.Select(h => new[]
        {
            h.Id, h.MaHopDong, h.TenHangMuc,
            h.KhoiLuongDuToan.ToString("N2"),
            FormatMoney(h.DonGiaDuToan),
            FormatMoney(h.ThanhTien),
            h.TrangThai.ToString()
        }).ToList();

        ShowTable(headers, rows);
    }

    public void HienThiDanhSachNhatKy(List<NhatKy> danhSach)
    {
        string[] headers = { "Mã NK", "Mã HM", "Ngày ghi", "Nội dung" };

        var rows = danhSach.Select(n => new[]
        {
            n.Id, n.MaHangMuc, FormatDate(n.NgayGhi), n.NoiDung
        }).ToList();

        ShowTable(headers, rows);
    }

    public void HienThiDanhSachNghiemThu(List<NghiemThu> danhSach)
    {
        string[] headers = { "Mã NT", "Mã HM", "Ngày NT", "KL nghiệm thu", "Hao hụt", "Kết quả", "Ghi chú" };

        var rows = danhSach.Select(n => new[]
        {
            n.Id, n.MaHangMuc, FormatDate(n.NgayNghiemThu),
            n.KhoiLuongNT.ToString("N2"),
            n.HaoHut.ToString("N2"),
            n.KetQua.ToString(),
            n.GhiChu
        }).ToList();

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

    private decimal ReadDecimalOrKeep(string prompt, decimal current)
    {
        while (true)
        {
            string s = ReadString(
                $"{prompt} [{current.ToString("N2", CultureInfo.InvariantCulture)}] (Enter để giữ nguyên)",
                allowEmpty: true);
            if (s.Length == 0) return current;

            s = s.Replace(",", "").Replace(" ", "");
            if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal v))
                return v;

            ShowError("Vui lòng nhập một số hợp lệ.");
        }
    }
}
