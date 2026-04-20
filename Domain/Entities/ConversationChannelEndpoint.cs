using ZawatSys.MicroLib.Shared.Common.Models;

namespace ZawatSys.MicroLib.Communication.Domain.Entities;

public sealed class ConversationChannelEndpoint : TenantEntity
{
    public string Channel { get; private set; } = string.Empty;
    public string Provider { get; private set; } = string.Empty;
    public string EndpointKey { get; private set; } = string.Empty;
    public string DisplayName { get; private set; } = string.Empty;

    public string? WebhookSecretRef { get; private set; }
    public string? AccessTokenSecretRef { get; private set; }
    public string? VerificationSecretRef { get; private set; }

    public bool InboundEnabled { get; private set; }
    public bool OutboundEnabled { get; private set; }
    public bool IsDefault { get; private set; }
    public string MetadataJson { get; private set; } = "{}";

    private ConversationChannelEndpoint()
    {
    }

    public ConversationChannelEndpoint(
        Guid tenantId,
        string channel,
        string provider,
        string endpointKey,
        string displayName,
        string? webhookSecretRef,
        string? accessTokenSecretRef,
        string? verificationSecretRef,
        bool inboundEnabled,
        bool outboundEnabled,
        bool isDefault,
        string? metadataJson = null)
    {
        if (tenantId == Guid.Empty)
        {
            throw new ArgumentException("TenantId is required.", nameof(tenantId));
        }

        if (string.IsNullOrWhiteSpace(channel))
        {
            throw new ArgumentException("Channel is required.", nameof(channel));
        }

        if (string.IsNullOrWhiteSpace(provider))
        {
            throw new ArgumentException("Provider is required.", nameof(provider));
        }

        if (string.IsNullOrWhiteSpace(endpointKey))
        {
            throw new ArgumentException("EndpointKey is required.", nameof(endpointKey));
        }

        if (string.IsNullOrWhiteSpace(displayName))
        {
            throw new ArgumentException("DisplayName is required.", nameof(displayName));
        }

        TenantId = tenantId;
        Channel = channel.Trim();
        Provider = provider.Trim();
        EndpointKey = endpointKey.Trim();
        DisplayName = displayName.Trim();
        WebhookSecretRef = string.IsNullOrWhiteSpace(webhookSecretRef) ? null : webhookSecretRef.Trim();
        AccessTokenSecretRef = string.IsNullOrWhiteSpace(accessTokenSecretRef) ? null : accessTokenSecretRef.Trim();
        VerificationSecretRef = string.IsNullOrWhiteSpace(verificationSecretRef) ? null : verificationSecretRef.Trim();
        InboundEnabled = inboundEnabled;
        OutboundEnabled = outboundEnabled;
        IsDefault = isDefault;
        MetadataJson = string.IsNullOrWhiteSpace(metadataJson) ? "{}" : metadataJson;
    }
}
