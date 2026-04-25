using ZawatSys.MicroLib.Shared.Common.Models;

namespace ZawatSys.MicroLib.Communication.Domain.Entities;

public sealed class ExternalIdentityBinding : TenantEntity
{
    public Guid ConversationChannelEndpointId { get; private set; }
    public ConversationChannelEndpoint ConversationChannelEndpoint { get; private set; } = null!;

    public string Channel { get; private set; } = string.Empty;
    public string ExternalUserId { get; private set; } = string.Empty;
    public string NormalizedExternalUserId { get; private set; } = string.Empty;
    public string? ExternalDisplayName { get; private set; }

    public Guid? ContactId { get; private set; }
    public Guid? SubjectId { get; private set; }
    public Guid? AccountId { get; private set; }

    public string? EntityType { get; private set; }
    public Guid? EntityId { get; private set; }

    public string BindingKind { get; private set; } = string.Empty;
    public string VerificationStatus { get; private set; } = string.Empty;

    public bool IsBlocked { get; private set; }
    public string? BlockReason { get; private set; }
    public DateTimeOffset? LastResolvedAt { get; private set; }
    public string MetadataJson { get; private set; } = "{}";

    private ExternalIdentityBinding()
    {
    }

    public ExternalIdentityBinding(
        Guid tenantId,
        Guid conversationChannelEndpointId,
        string channel,
        string externalUserId,
        string normalizedExternalUserId,
        string bindingKind,
        string verificationStatus,
        string? externalDisplayName = null,
        Guid? contactId = null,
        Guid? subjectId = null,
        Guid? accountId = null,
        string? entityType = null,
        Guid? entityId = null,
        bool isBlocked = false,
        string? blockReason = null,
        DateTimeOffset? lastResolvedAt = null,
        string? metadataJson = null)
    {
        if (tenantId == Guid.Empty)
        {
            throw new ArgumentException("TenantId is required.", nameof(tenantId));
        }

        if (conversationChannelEndpointId == Guid.Empty)
        {
            throw new ArgumentException("ConversationChannelEndpointId is required.", nameof(conversationChannelEndpointId));
        }

        if (string.IsNullOrWhiteSpace(channel))
        {
            throw new ArgumentException("Channel is required.", nameof(channel));
        }

        if (string.IsNullOrWhiteSpace(externalUserId))
        {
            throw new ArgumentException("ExternalUserId is required.", nameof(externalUserId));
        }

        if (string.IsNullOrWhiteSpace(normalizedExternalUserId))
        {
            throw new ArgumentException("NormalizedExternalUserId is required.", nameof(normalizedExternalUserId));
        }

        if (string.IsNullOrWhiteSpace(bindingKind))
        {
            throw new ArgumentException("BindingKind is required.", nameof(bindingKind));
        }

        if (string.IsNullOrWhiteSpace(verificationStatus))
        {
            throw new ArgumentException("VerificationStatus is required.", nameof(verificationStatus));
        }

        if (!isBlocked && !string.IsNullOrWhiteSpace(blockReason))
        {
            throw new ArgumentException("BlockReason can only be provided when IsBlocked is true.", nameof(blockReason));
        }

        TenantId = tenantId;
        ConversationChannelEndpointId = conversationChannelEndpointId;
        Channel = channel.Trim();
        ExternalUserId = externalUserId.Trim();
        NormalizedExternalUserId = normalizedExternalUserId.Trim();
        BindingKind = bindingKind.Trim();
        VerificationStatus = verificationStatus.Trim();
        ExternalDisplayName = string.IsNullOrWhiteSpace(externalDisplayName) ? null : externalDisplayName.Trim();
        ContactId = contactId;
        SubjectId = subjectId;
        AccountId = accountId;
        EntityType = string.IsNullOrWhiteSpace(entityType) ? null : entityType.Trim();
        EntityId = entityId;
        IsBlocked = isBlocked;
        BlockReason = string.IsNullOrWhiteSpace(blockReason) ? null : blockReason.Trim();
        LastResolvedAt = lastResolvedAt;
        MetadataJson = string.IsNullOrWhiteSpace(metadataJson) ? "{}" : metadataJson;
    }

    public void MarkResolved(DateTimeOffset resolvedAt, string? externalDisplayName = null)
    {
        LastResolvedAt = resolvedAt;

        if (!string.IsNullOrWhiteSpace(externalDisplayName))
        {
            ExternalDisplayName = externalDisplayName.Trim();
        }
    }
}
