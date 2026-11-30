namespace HeThongQuanLyDuAn.Exceptions;

public class VuotHanMucVonException : DomainValidationException
{
    public VuotHanMucVonException(string message) : base(message) { }

    public VuotHanMucVonException(string message, Exception innerException)
        : base(message, innerException) { }
}
