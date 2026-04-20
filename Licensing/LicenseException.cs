namespace ZawatSys.MicroLib.Communication.Licensing;

public sealed class LicenseException : Exception
{
    public LicenseException(string message) : base(message)
    {
    }

    public LicenseException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
