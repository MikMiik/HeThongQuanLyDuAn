namespace HeThongQuanLyDuAn.Exceptions;

public class HopDongHetHanException : DomainValidationException
{
    public HopDongHetHanException(string message) : base(message) { }

    public HopDongHetHanException(string message, Exception innerException)
        : base(message, innerException) { }
}