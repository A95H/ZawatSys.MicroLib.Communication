namespace ZawatSys.MicroLib.Communication.Licensing;

public static class ZawatSysMetadata
{
    public const string ProductId = "ZawatSys.MicroLib.Communication";

    // NOTE:
    // - This is intentionally a placeholder key in source control.
    // - Production/QA environments must supply a real key via configuration override.
    // - Validation fails fast in non-development environments when placeholder remains.
    public const string PublicKeyPlaceholder = "embedded-public-key-placeholder";

    public static class ZawatSysPublicKey
    {
        public const string PublicKeyPem = PublicKeyPlaceholder;
    }
}
