using HeThongQuanLyDuAn.Exceptions;
using HeThongQuanLyDuAn.Interfaces;

namespace HeThongQuanLyDuAn.Models;


public class ThanhVien : IEntity, IKiemTraHopLe
{
    private string _id = string.Empty;
    private string _maPhongBan = string.Empty;
    private string _hoTen = string.Empty;
    private string _soDienThoai = string.Empty;

    public string Id
    {
        get => _id;
        set => _id = value?.Trim() ?? string.Empty;
    }

    public string MaPhongBan
    {
        get => _maPhongBan;
        set => _maPhongBan = value?.Trim() ?? string.Empty;
    }

    public string HoTen
    {
        get => _hoTen;
        set => _hoTen = value?.Trim() ?? string.Empty;
    }

    public string SoDienThoai
    {
        get => _soDienThoai;
        set => _soDienThoai = value?.Trim() ?? string.Empty;
    }

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(HoTen))
            throw new DomainValidationException("Họ tên thành viên không được để trống.");

        if (string.IsNullOrWhiteSpace(MaPhongBan))
            throw new DomainValidationException("Thành viên phải thuộc một phòng ban.");
    }
}