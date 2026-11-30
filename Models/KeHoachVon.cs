using HeThongQuanLyDuAn.Exceptions;
using HeThongQuanLyDuAn.Interfaces;

namespace HeThongQuanLyDuAn.Models;

public class KeHoachVon : IEntity, IKiemTraHopLe
{
    private string _id = string.Empty;
    private string _maDuAn = string.Empty;
    private int _nam;
    private decimal _soVonPhanBo;

    public string Id
    {
        get => _id;
        set => _id = value?.Trim() ?? string.Empty;
    }

    public string MaDuAn
    {
        get => _maDuAn;
        set => _maDuAn = value?.Trim() ?? string.Empty;
    }

    public int Nam
    {
        get => _nam;
        set => _nam = value;
    }

    public decimal SoVonPhanBo
    {
        get => _soVonPhanBo;
        set => _soVonPhanBo = value;
    }

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(MaDuAn))
            throw new DomainValidationException("Kế hoạch vốn phải thuộc một dự án.");

        if (Nam < 2000 || Nam > 2100)
            throw new DomainValidationException("Năm kế hoạch vốn không hợp lệ (2000 - 2100).");

        if (SoVonPhanBo <= 0)
            throw new DomainValidationException("Số vốn phân bổ phải lớn hơn 0.");
    }
}
