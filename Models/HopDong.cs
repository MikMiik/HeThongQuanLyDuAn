using HeThongQuanLyDuAn.Exceptions;
using HeThongQuanLyDuAn.Interfaces;

namespace HeThongQuanLyDuAn.Models;

public class HopDong : IEntity, IKiemTraHopLe
{
    private string _id = string.Empty;
    private string _maDuAn = string.Empty;
    private string _maNhaThau = string.Empty;
    private string _tenHopDong = string.Empty;
    private decimal _giaTriHopDong;
    private DateTime _ngayKy;
    private DateTime _ngayHetHan;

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

    public string MaNhaThau
    {
        get => _maNhaThau;
        set => _maNhaThau = value?.Trim() ?? string.Empty;
    }

    public string TenHopDong
    {
        get => _tenHopDong;
        set => _tenHopDong = value?.Trim() ?? string.Empty;
    }

    public decimal GiaTriHopDong
    {
        get => _giaTriHopDong;
        set => _giaTriHopDong = value;
    }

    public DateTime NgayKy
    {
        get => _ngayKy;
        set => _ngayKy = value;
    }

    public DateTime NgayHetHan
    {
        get => _ngayHetHan;
        set => _ngayHetHan = value;
    }

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(TenHopDong))
            throw new DomainValidationException("Tên hợp đồng không được để trống.");

        if (string.IsNullOrWhiteSpace(MaDuAn))
            throw new DomainValidationException("Hợp đồng phải thuộc một dự án.");

        if (string.IsNullOrWhiteSpace(MaNhaThau))
            throw new DomainValidationException("Hợp đồng phải có nhà thầu trúng thầu.");

        if (GiaTriHopDong <= 0)
            throw new DomainValidationException("Giá trị hợp đồng phải lớn hơn 0.");

        if (NgayKy == default || NgayHetHan == default)
            throw new DomainValidationException("Ngày ký và ngày hết hạn phải được nhập.");

        if (NgayHetHan < NgayKy)
            throw new HopDongHetHanException("Ngày hết hạn phải lớn hơn hoặc bằng ngày ký.");
    }
}