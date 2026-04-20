namespace ZawatSys.MicroLib.Communication.Licensing;

public static class LicenseEnforcement
{
    private static bool _isInitialized;
    private static readonly object SyncRoot = new();

    public static void MarkAsInitialized()
    {
        lock (SyncRoot)
        {
            _isInitialized = true;
        }
    }

    public static void EnsureInitialized()
    {
        lock (SyncRoot)
        {
            if (_isInitialized)
            {
                return;
            }

            var libraryVersion = typeof(LicenseEnforcement).Assembly.GetName().Version?.ToString() ?? "Unknown";
            throw new LicenseException(
                $"ZawatSys.MicroLib.Communication v{libraryVersion} requires a valid license.\n" +
                "Product: MicroLib.Communication\n" +
                "Initialization Required:\n" +
                "  services.AddCommunicationMicroLibWithLicenseContent(...);\n" +
                "Support: Contact ZawatSys for license assistance");
        }
    }

    public static bool IsInitialized
    {
        get
        {
            lock (SyncRoot)
            {
                return _isInitialized;
            }
        }
    }

    public static void ResetForTests()
    {
        lock (SyncRoot)
        {
            _isInitialized = false;
        }
    }
}
