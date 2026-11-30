using HeThongQuanLyDuAn.Enums;
using HeThongQuanLyDuAn.Exceptions;
using HeThongQuanLyDuAn.Interfaces;

namespace HeThongQuanLyDuAn.Models;

public class HangMuc : IEntity, IKiemTraHopLe
{
    private string _id = string.Empty;
    private string _maHopDong = string.Empty;
    private string _tenHangMuc = string.Empty;
    private decimal _khoiLuongDuToan;
    private decimal _donGiaDuToan;
    private TrangThaiHangMuc _trangThai = TrangThaiHangMuc.ChuaThiCong;

    public string Id
    {
        get => _id;
        set => _id = value?.Trim() ?? string.Empty;
    }

    public string MaHopDong
    {
        get => _maHopDong;
        set => _maHopDong = value?.Trim() ?? string.Empty;
    }

    public string TenHangMuc
    {
        get => _tenHangMuc;
        set => _tenHangMuc = value?.Trim() ?? string.Empty;
    }

    public decimal KhoiLuongDuToan
    {
        get => _khoiLuongDuToan;
        set => _khoiLuongDuToan = value;
    }

    public decimal DonGiaDuToan
    {
        get => _donGiaDuToan;
        set => _donGiaDuToan = value;
    }

    public TrangThaiHangMuc TrangThai
    {
        get => _trangThai;
        set => _trangThai = value;
    }

    public decimal ThanhTien => TinhThanhTien();

    public decimal TinhThanhTien() => _khoiLuongDuToan * _donGiaDuToan;

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(MaHopDong))
            throw new DomainValidationException("Hạng mục phải thuộc một hợp đồng.");

        if (string.IsNullOrWhiteSpace(TenHangMuc))
            throw new DomainValidationException("Tên hạng mục không được để trống.");

        if (KhoiLuongDuToan <= 0)
            throw new DomainValidationException("Khối lượng dự toán phải lớn hơn 0.");

        if (DonGiaDuToan <= 0)
            throw new DomainValidationException("Đơn giá dự toán phải lớn hơn 0.");
    }
}
