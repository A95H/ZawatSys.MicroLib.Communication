namespace ZawatSys.MicroLib.Communication.Licensing;

public sealed class LicenseManager
{
    public LicenseInfo? Current { get; private set; }

    public void Initialize(LicenseInfo info)
    {
        if (info is null)
        {
            throw new ArgumentNullException(nameof(info));
        }

        Current = info;
    }

    public bool IsInitialized => Current is not null;
}
