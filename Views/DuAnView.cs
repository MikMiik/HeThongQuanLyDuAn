using System.Globalization;
using HeThongQuanLyDuAn.Models;

namespace HeThongQuanLyDuAn.Views;

public class DuAnView : BaseConsoleView
{

    public override void ShowMenu()
    {
        ShowTitle("Quản lý dự án");
        Console.WriteLine("1. Quản lý đối tác (chủ đầu tư, nhà thầu)");
        Console.WriteLine("2. Thêm dự án");
        Console.WriteLine("3. Sửa dự án");
        Console.WriteLine("4. Xóa dự án");
        Console.WriteLine("5. Tìm kiếm dự án");
        Console.WriteLine("6. Phê duyệt / chuyển trạng thái dự án");
        Console.WriteLine("7. Xem danh sách dự án");
        Console.WriteLine("0. Quay lại");
    }

    public int ChonChucNang() => ReadMenuChoice(0, 7);

    public void ShowDoiTacMenu()
    {
        ShowTitle("Quản lý đối tác");
        Console.WriteLine("1. Thêm chủ đầu tư");
        Console.WriteLine("2. Thêm nhà thầu");
        Console.WriteLine("3. Xem danh sách chủ đầu tư");
        Console.WriteLine("4. Xem danh sách nhà thầu");
        Console.WriteLine("5. Xóa chủ đầu tư");
        Console.WriteLine("6. Xóa nhà thầu");
        Console.WriteLine("0. Quay lại");
    }

    public int ChonChucNangDoiTac() => ReadMenuChoice(0, 6);

    public int ChonTieuChiTimKiem()
    {
        Console.WriteLine("Tìm kiếm theo:");
        Console.WriteLine("1. Mã dự án");
        Console.WriteLine("2. Tên dự án");
        Console.WriteLine("3. Mã chủ đầu tư");
        Console.WriteLine("4. Trạng thái");
        Console.WriteLine("5. Năm thực hiện");
        Console.WriteLine("0. Hủy");
        return ReadMenuChoice(0, 5, "Chọn tiêu chí");
    }


    public ChuDauTu NhapChuDauTu()
    {
        var chuDauTu = new ChuDauTu();
        NhapThongTinDoiTac(chuDauTu);
        return chuDauTu;
    }

    public NhaThau NhapNhaThau()
    {
        var nhaThau = new NhaThau();
        NhapThongTinDoiTac(nhaThau);
        nhaThau.LinhVuc = ReadString("Lĩnh vực hoạt động");
        return nhaThau;
    }

    private void NhapThongTinDoiTac(DoiTac doiTac)
    {
        doiTac.Id = ReadString("Mã đối tác");
        doiTac.MaSoThue = ReadString("Mã số thuế");
        doiTac.TenDoiTac = ReadString("Tên đối tác");
        doiTac.DiaChi = ReadString("Địa chỉ");
        doiTac.SoDienThoai = ReadString("Số điện thoại");
        doiTac.Email = ReadString("Email (có thể để trống)", allowEmpty: true);
        doiTac.NguoiDaiDien = ReadString("Người đại diện");
    }

    public DuAn NhapDuAnMoi()
    {
        var duAn = new DuAn();
        duAn.Id = ReadString("Mã dự án");
        duAn.TenDuAn = ReadString("Tên dự án");
        duAn.DiaDiem = ReadString("Địa điểm");
        duAn.NgayBatDau = ReadDate("Ngày bắt đầu");
        duAn.NgayKetThuc = ReadDate("Ngày kết thúc");
        duAn.TongVonDuToan = ReadDecimal("Tổng vốn dự toán (VNĐ)");
        duAn.MaChuDauTu = ReadString("Mã chủ đầu tư");
        duAn.MaPhong = ReadString("Mã phòng ban giám sát");
        return duAn;
    }


    public void NhapThongTinSua(DuAn duAn)
    {
        duAn.TenDuAn = ReadStringOrKeep("Tên dự án", duAn.TenDuAn);
        duAn.DiaDiem = ReadStringOrKeep("Địa điểm", duAn.DiaDiem);
        duAn.NgayBatDau = ReadDateOrKeep("Ngày bắt đầu", duAn.NgayBatDau);
        duAn.NgayKetThuc = ReadDateOrKeep("Ngày kết thúc", duAn.NgayKetThuc);
        duAn.TongVonDuToan = ReadDecimalOrKeep("Tổng vốn dự toán", duAn.TongVonDuToan);
        duAn.MaChuDauTu = ReadStringOrKeep("Mã chủ đầu tư", duAn.MaChuDauTu);
        duAn.MaPhong = ReadStringOrKeep("Mã phòng ban", duAn.MaPhong);
    }

    public string NhapMa(string prompt) => ReadString(prompt);

    public string NhapTuKhoa(string prompt) => ReadString(prompt);

    public int NhapNam() => ReadInt("Năm");

    public bool XacNhan(string prompt) => Confirm(prompt);


    public void HienTieuDe(string title) => ShowTitle(title);

    public void DungManHinh() => Pause();

    public void HienThiDanhSachDuAn(List<DuAn> danhSach)
    {
        string[] headers =
        {
            "Mã", "Tên dự án", "Địa điểm", "Bắt đầu", "Kết thúc",
            "Tổng vốn", "Trạng thái", "Chủ đầu tư", "Phòng"
        };

        var rows = danhSach.Select(d => new[]
        {
            d.Id, d.TenDuAn, d.DiaDiem, FormatDate(d.NgayBatDau), FormatDate(d.NgayKetThuc),
            FormatMoney(d.TongVonDuToan), d.TrangThai.ToString(), d.MaChuDauTu, d.MaPhong
        }).ToList();

        ShowTable(headers, rows);
    }

    public void HienThiChiTietDuAn(DuAn d)
    {
        ShowTitle("Chi tiết dự án");
        Console.WriteLine($"Mã dự án      : {d.Id}");
        Console.WriteLine($"Tên dự án     : {d.TenDuAn}");
        Console.WriteLine($"Địa điểm      : {d.DiaDiem}");
        Console.WriteLine($"Thời gian     : {FormatDate(d.NgayBatDau)} - {FormatDate(d.NgayKetThuc)}");
        Console.WriteLine($"Tổng vốn      : {FormatMoney(d.TongVonDuToan)} VNĐ");
        Console.WriteLine($"Trạng thái    : {d.TrangThai}");
        Console.WriteLine($"Chủ đầu tư    : {d.MaChuDauTu}");
        Console.WriteLine($"Phòng giám sát: {d.MaPhong}");
    }

    public void HienThiDanhSachChuDauTu(List<ChuDauTu> danhSach)
    {
        string[] headers = { "Mã", "Mã số thuế", "Tên", "Địa chỉ", "Điện thoại", "Email", "Người đại diện" };

        var rows = danhSach.Select(c => new[]
        {
            c.Id, c.MaSoThue, c.TenDoiTac, c.DiaChi, c.SoDienThoai, c.Email, c.NguoiDaiDien
        }).ToList();

        ShowTable(headers, rows);
    }

    public void HienThiDanhSachNhaThau(List<NhaThau> danhSach)
    {
        string[] headers = { "Mã", "Mã số thuế", "Tên", "Địa chỉ", "Điện thoại", "Email", "Người đại diện", "Lĩnh vực" };

        var rows = danhSach.Select(n => new[]
        {
            n.Id, n.MaSoThue, n.TenDoiTac, n.DiaChi, n.SoDienThoai, n.Email, n.NguoiDaiDien, n.LinhVuc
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