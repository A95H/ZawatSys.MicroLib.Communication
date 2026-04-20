using System.Reflection;

namespace ZawatSys.MicroLib.Communication.Licensing;

public static class LicenseInitializer
{
    public static LicenseInfo InitializeFromContent(
        string licenseJson,
        string publicKeyPem,
        LicenseManager licenseManager)
    {
        var assemblyVersion = Assembly.GetExecutingAssembly().GetName().Version
            ?? throw new LicenseException("Unable to determine library version.");

        var license = LicenseValidator.ValidateWithVersion(licenseJson, publicKeyPem, assemblyVersion);
        licenseManager.Initialize(license);

        return license;
    }

    public static Version GetLibraryVersion()
    {
        return Assembly.GetExecutingAssembly().GetName().Version ?? new Version(1, 0, 0);
    }
}
