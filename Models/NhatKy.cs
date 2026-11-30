using HeThongQuanLyDuAn.Exceptions;
using HeThongQuanLyDuAn.Interfaces;

namespace HeThongQuanLyDuAn.Models;

public class NhatKy : IEntity, IKiemTraHopLe
{
    private string _id = string.Empty;
    private string _maHangMuc = string.Empty;
    private DateTime _ngayGhi;
    private string _noiDung = string.Empty;

    public string Id
    {
        get => _id;
        set => _id = value?.Trim() ?? string.Empty;
    }

    public string MaHangMuc
    {
        get => _maHangMuc;
        set => _maHangMuc = value?.Trim() ?? string.Empty;
    }

    public DateTime NgayGhi
    {
        get => _ngayGhi;
        set => _ngayGhi = value;
    }

    public string NoiDung
    {
        get => _noiDung;
        set => _noiDung = value?.Trim() ?? string.Empty;
    }

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(MaHangMuc))
            throw new DomainValidationException("Nhật ký phải gắn với một hạng mục.");

        if (NgayGhi == default)
            throw new DomainValidationException("Ngày ghi nhật ký phải được nhập.");

        if (string.IsNullOrWhiteSpace(NoiDung))
            throw new DomainValidationException("Nội dung nhật ký không được để trống.");
    }
}
