using HeThongQuanLyDuAn.Enums;
using HeThongQuanLyDuAn.Exceptions;
using HeThongQuanLyDuAn.Interfaces;

namespace HeThongQuanLyDuAn.Models;

public class GiaiNgan : IEntity, IKiemTraHopLe
{
    private string _id = string.Empty;
    private string _maHopDong = string.Empty;
    private string _maKeHoachVon = string.Empty;
    private decimal _soTienGiaiNgan;
    private PhuongThucThanhToan _phuongThucTT = PhuongThucThanhToan.ChuyenKhoanKhoBac;
    private TrangThaiGiaiNgan _trangThai = TrangThaiGiaiNgan.DangXuLy;
    private string _noiDung = string.Empty;
    private DateTime _ngayGiaiNgan;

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

    public string MaKeHoachVon
    {
        get => _maKeHoachVon;
        set => _maKeHoachVon = value?.Trim() ?? string.Empty;
    }

    public decimal SoTienGiaiNgan
    {
        get => _soTienGiaiNgan;
        set => _soTienGiaiNgan = value;
    }

    public PhuongThucThanhToan PhuongThucTT
    {
        get => _phuongThucTT;
        set => _phuongThucTT = value;
    }

    public TrangThaiGiaiNgan TrangThai
    {
        get => _trangThai;
        set => _trangThai = value;
    }

    public string NoiDung
    {
        get => _noiDung;
        set => _noiDung = value?.Trim() ?? string.Empty;
    }

    public DateTime NgayGiaiNgan
    {
        get => _ngayGiaiNgan;
        set => _ngayGiaiNgan = value;
    }

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(MaHopDong))
            throw new DomainValidationException("Đợt giải ngân phải gắn với một hợp đồng.");

        if (string.IsNullOrWhiteSpace(MaKeHoachVon))
            throw new DomainValidationException("Đợt giải ngân phải gắn với một kế hoạch vốn.");

        if (SoTienGiaiNgan <= 0)
            throw new DomainValidationException("Số tiền giải ngân phải lớn hơn 0.");

        if (NgayGiaiNgan == default)
            throw new DomainValidationException("Ngày giải ngân phải được nhập.");
    }
}
