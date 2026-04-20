using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace ZawatSys.MicroLib.Communication.Licensing;

public static class LicenseValidator
{
    public static LicenseInfo Validate(string licenseJson, string publicKeyPem)
    {
        if (string.IsNullOrWhiteSpace(licenseJson))
        {
            throw new LicenseException("License content is empty.");
        }

        if (string.IsNullOrWhiteSpace(publicKeyPem))
        {
            throw new LicenseException("Public key is required for license validation.");
        }

        LicenseInfo license;
        try
        {
            license = JsonSerializer.Deserialize<LicenseInfo>(licenseJson)
                      ?? throw new LicenseException("Invalid license format.");
        }
        catch (JsonException ex)
        {
            throw new LicenseException("Failed to parse license file.", ex);
        }

        ValidateRequiredFields(license);

        if (DateTime.UtcNow > license.ExpiryDate)
        {
            throw new LicenseException($"License expired on {license.ExpiryDate:yyyy-MM-dd}.");
        }

        if (!VerifySignature(licenseJson, license.Signature, publicKeyPem))
        {
            throw new LicenseException("License signature verification failed. License may have been tampered with.");
        }

        return license;
    }

    public static LicenseInfo ValidateWithVersion(
        string licenseJson,
        string publicKeyPem,
        Version libraryVersion)
    {
        var license = Validate(licenseJson, publicKeyPem);

        if (!license.Product.Equals("MicroLib.Communication", StringComparison.OrdinalIgnoreCase))
        {
            throw new LicenseException($"License is for '{license.Product}', not 'MicroLib.Communication'.");
        }

        if (!IsVersionAllowed(libraryVersion, license.AllowedVersion))
        {
            throw new LicenseException(
                $"Library version {libraryVersion} is not allowed by license. " +
                $"Licensed version: {license.AllowedVersion}");
        }

        return license;
    }

    public static void ValidateProductBinding(LicenseInfo license, string expectedProductId)
    {
        if (string.IsNullOrWhiteSpace(expectedProductId))
        {
            throw new ArgumentException("ProductId cannot be empty.", nameof(expectedProductId));
        }

        if (!license.ProductId.Equals(expectedProductId, StringComparison.OrdinalIgnoreCase))
        {
            throw new LicenseException(
                $"License product binding mismatch.\n" +
                $"  License is bound to: '{license.ProductId}'\n" +
                $"  Current application: '{expectedProductId}'\n" +
                "This license cannot be used with this application.");
        }
    }

    private static bool VerifySignature(string licenseJson, string signature, string publicKeyPem)
    {
        try
        {
            var contentToVerify = ExtractContentWithoutSignature(licenseJson);

            using var rsa = RSA.Create();
            rsa.ImportFromPem(publicKeyPem);

            var dataBytes = Encoding.UTF8.GetBytes(contentToVerify);
            var signatureBytes = Convert.FromBase64String(signature);

            return rsa.VerifyData(
                dataBytes,
                signatureBytes,
                HashAlgorithmName.SHA256,
                RSASignaturePadding.Pkcs1);
        }
        catch (Exception ex)
        {
            throw new LicenseException("Signature verification failed.", ex);
        }
    }

    private static bool IsVersionAllowed(Version libraryVersion, string allowedVersion)
    {
        if (string.IsNullOrWhiteSpace(allowedVersion))
        {
            return false;
        }

        var parts = allowedVersion.Split('.');

        if (parts.Length == 1)
        {
            if (parts[0] is "x" or "*")
            {
                return true;
            }

            return libraryVersion.Major.ToString() == parts[0];
        }

        if (parts.Length == 2)
        {
            if (libraryVersion.Major.ToString() != parts[0])
            {
                return false;
            }

            if (parts[1] is "x" or "*")
            {
                return true;
            }

            return libraryVersion.Minor.ToString() == parts[1];
        }

        if (parts.Length >= 3)
        {
            if (libraryVersion.Major.ToString() != parts[0])
            {
                return false;
            }

            if (libraryVersion.Minor.ToString() != parts[1])
            {
                return false;
            }

            if (parts[2] is "x" or "*")
            {
                return true;
            }

            return libraryVersion.Build.ToString() == parts[2];
        }

        return false;
    }

    private static string ExtractContentWithoutSignature(string licenseJson)
    {
        using var doc = JsonDocument.Parse(licenseJson);
        var root = doc.RootElement;
        var contentDict = new SortedDictionary<string, object?>(StringComparer.Ordinal);

        foreach (var prop in root.EnumerateObject())
        {
            if (prop.NameEquals("Signature"))
            {
                continue;
            }

            contentDict[prop.Name] = JsonElementToObject(prop.Value);
        }

        return JsonSerializer.Serialize(contentDict, new JsonSerializerOptions
        {
            WriteIndented = false
        });
    }

    private static object? JsonElementToObject(JsonElement element)
    {
        return element.ValueKind switch
        {
            JsonValueKind.String => element.GetString(),
            JsonValueKind.Number => element.TryGetInt64(out var l) ? l : element.GetDouble(),
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            JsonValueKind.Null => null,
            JsonValueKind.Array => element.EnumerateArray().Select(JsonElementToObject).ToList(),
            JsonValueKind.Object => element.EnumerateObject().ToDictionary(p => p.Name, p => JsonElementToObject(p.Value)),
            _ => throw new LicenseException($"Unsupported JSON type: {element.ValueKind}")
        };
    }

    private static void ValidateRequiredFields(LicenseInfo license)
    {
        if (string.IsNullOrWhiteSpace(license.Client))
        {
            throw new LicenseException("License must contain a valid client name.");
        }

        if (string.IsNullOrWhiteSpace(license.Product))
        {
            throw new LicenseException("License must contain a valid product name.");
        }

        if (string.IsNullOrWhiteSpace(license.ProductId))
        {
            throw new LicenseException("License must contain a valid ProductId.");
        }

        if (string.IsNullOrWhiteSpace(license.AllowedVersion))
        {
            throw new LicenseException("License must contain an allowed version.");
        }

        if (string.IsNullOrWhiteSpace(license.Signature))
        {
            throw new LicenseException("License must contain a valid signature.");
        }

        if (license.ExpiryDate == default)
        {
            throw new LicenseException("License must contain a valid expiry date.");
        }
    }
}
