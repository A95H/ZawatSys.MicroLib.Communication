using Microsoft.Extensions.DependencyInjection;
using ZawatSys.MicroLib.Communication.Licensing;

namespace ZawatSys.MicroLib.Communication.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCommunicationMicroLibWithLicenseContent(
        this IServiceCollection services,
        string licenseJson,
        bool allowPlaceholderPublicKeyForDevelopment = false,
        string? publicKeyPemOverride = null)
    {
        var licenseManager = new LicenseManager();

        var publicKeyPem = string.IsNullOrWhiteSpace(publicKeyPemOverride)
            ? ZawatSysMetadata.ZawatSysPublicKey.PublicKeyPem
            : publicKeyPemOverride;

        var isPlaceholderKey = string.Equals(
            publicKeyPem,
            ZawatSysMetadata.PublicKeyPlaceholder,
            StringComparison.Ordinal);

        if (isPlaceholderKey && !allowPlaceholderPublicKeyForDevelopment)
        {
            throw new LicenseException(
                "Embedded Communication public key placeholder is not allowed outside development. " +
                "Provide a real public key using configuration override.");
        }

        if (isPlaceholderKey)
        {
            // Safe development-only behavior: keep startup deterministic while avoiding real key leaks.
            // License object is parsed and minimally validated, but signature verification is intentionally skipped.
            var parsed = System.Text.Json.JsonSerializer.Deserialize<LicenseInfo>(licenseJson)
                         ?? throw new LicenseException("Invalid license format.");

            LicenseValidator.ValidateProductBinding(parsed, ZawatSysMetadata.ProductId);
            licenseManager.Initialize(parsed);
            LicenseEnforcement.MarkAsInitialized();

            return services.AddCommunicationMicroLibInternal(licenseManager);
        }

        var license = LicenseInitializer.InitializeFromContent(
            licenseJson,
            publicKeyPem,
            licenseManager);

        LicenseValidator.ValidateProductBinding(license, ZawatSysMetadata.ProductId);
        LicenseEnforcement.MarkAsInitialized();

        return services.AddCommunicationMicroLibInternal(licenseManager);
    }

    private static IServiceCollection AddCommunicationMicroLibInternal(
        this IServiceCollection services,
        LicenseManager licenseManager)
    {
        services.AddSingleton(licenseManager);

        return services;
    }

    public static IServiceCollection CustomizeCommunicationServices(
        this IServiceCollection services,
        Action<IServiceCollection> customRegistration)
    {
        customRegistration(services);
        return services;
    }
}
