using HeThongQuanLyDuAn.Enums;
using HeThongQuanLyDuAn.Exceptions;
using HeThongQuanLyDuAn.Interfaces;

namespace HeThongQuanLyDuAn.Models;

public class NghiemThu : IEntity, IKiemTraHopLe
{
    private string _id = string.Empty;
    private string _maHangMuc = string.Empty;
    private DateTime _ngayNghiemThu;
    private KetQuaNghiemThu _ketQua = KetQuaNghiemThu.Dat;
    private decimal _khoiLuongNT;
    private decimal _haoHut;
    private string _ghiChu = string.Empty;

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

    public DateTime NgayNghiemThu
    {
        get => _ngayNghiemThu;
        set => _ngayNghiemThu = value;
    }

    public KetQuaNghiemThu KetQua
    {
        get => _ketQua;
        set => _ketQua = value;
    }

    public decimal KhoiLuongNT
    {
        get => _khoiLuongNT;
        set => _khoiLuongNT = value;
    }

    public decimal HaoHut
    {
        get => _haoHut;
        set => _haoHut = value;
    }

    public string GhiChu
    {
        get => _ghiChu;
        set => _ghiChu = value?.Trim() ?? string.Empty;
    }

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(MaHangMuc))
            throw new DomainValidationException("Biên bản nghiệm thu phải gắn với một hạng mục.");

        if (NgayNghiemThu == default)
            throw new DomainValidationException("Ngày nghiệm thu phải được nhập.");

        if (KhoiLuongNT <= 0)
            throw new DomainValidationException("Khối lượng nghiệm thu phải lớn hơn 0.");

        if (HaoHut < 0)
            throw new DomainValidationException("Hao hụt không được âm.");
    }
}
