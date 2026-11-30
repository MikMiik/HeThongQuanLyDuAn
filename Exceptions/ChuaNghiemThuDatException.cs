namespace HeThongQuanLyDuAn.Exceptions;

public class ChuaNghiemThuDatException : DomainValidationException
{
    public ChuaNghiemThuDatException(string message) : base(message) { }

    public ChuaNghiemThuDatException(string message, Exception innerException)
        : base(message, innerException) { }
}
