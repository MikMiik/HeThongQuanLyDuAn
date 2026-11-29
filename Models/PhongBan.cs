using HeThongQuanLyDuAn.Exceptions;
using HeThongQuanLyDuAn.Interfaces;

namespace HeThongQuanLyDuAn.Models;

public class PhongBan : IEntity, IKiemTraHopLe
{
    private string _id = string.Empty;
    private string _tenPhong = string.Empty;
    private string _truongPhongId = string.Empty;

    public string Id
    {
        get => _id;
        set => _id = value?.Trim() ?? string.Empty;
    }

    public string TenPhong
    {
        get => _tenPhong;
        set => _tenPhong = value?.Trim() ?? string.Empty;
    }


    public string TruongPhongId
    {
        get => _truongPhongId;
        set => _truongPhongId = value?.Trim() ?? string.Empty;
    }

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(TenPhong))
            throw new DomainValidationException("Tên phòng ban không được để trống.");
    }
}