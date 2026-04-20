namespace ZawatSys.MicroLib.Communication.Licensing;

/// <summary>
/// Represents license information for Communication MicroLib.
/// </summary>
public sealed class LicenseInfo
{
    public string Client { get; init; } = default!;

    public string Product { get; init; } = default!;

    public string ProductId { get; init; } = default!;

    public string AllowedVersion { get; init; } = default!;

    public DateTimeOffset ExpiryDate { get; init; }

    public string? Tier { get; init; }

    public string Signature { get; init; } = default!;

    public DateTimeOffset IssuedDate { get; init; }

    public string? MachineId { get; init; }
}
