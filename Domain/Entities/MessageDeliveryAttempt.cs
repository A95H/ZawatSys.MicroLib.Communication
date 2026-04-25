using System.Collections.ObjectModel;
using ZawatSys.MicroLib.Shared.Common.Models;

namespace ZawatSys.MicroLib.Communication.Domain.Entities;

public sealed class MessageDeliveryAttempt : TenantEntity
{
    public const string DeliveryStatusQueued = "QUEUED";
    public const string DeliveryStatusAccepted = "ACCEPTED";
    public const string DeliveryStatusSent = "SENT";
    public const string DeliveryStatusDelivered = "DELIVERED";
    public const string DeliveryStatusRead = "READ";
    public const string DeliveryStatusFailed = "FAILED";

    private static readonly ReadOnlyCollection<string> AllowedDeliveryStatuses =
        new([
            DeliveryStatusQueued,
            DeliveryStatusAccepted,
            DeliveryStatusSent,
            DeliveryStatusDelivered,
            DeliveryStatusRead,
            DeliveryStatusFailed
        ]);

    private static readonly ReadOnlyCollection<string> TerminalDeliveryStatuses =
        new([DeliveryStatusDelivered, DeliveryStatusRead, DeliveryStatusFailed]);

    public Guid ConversationMessageId { get; private set; }
    public ConversationMessage ConversationMessage { get; private set; } = null!;

    public Guid ConversationChannelEndpointId { get; private set; }
    public ConversationChannelEndpoint ConversationChannelEndpoint { get; private set; } = null!;

    public int AttemptNumber { get; private set; }
    public string? ProviderMessageId { get; private set; }
    public string DeliveryStatus { get; private set; } = string.Empty;
    public int? HttpStatusCode { get; private set; }
    public string? ErrorCode { get; private set; }
    public string? ErrorMessageRedacted { get; private set; }
    public DateTimeOffset AttemptedAt { get; private set; }
    public DateTimeOffset? NextRetryAt { get; private set; }
    public DateTimeOffset? FinalizedAt { get; private set; }
    public bool IsFinal { get; private set; }
    public string MetadataJson { get; private set; } = "{}";

    private MessageDeliveryAttempt()
    {
    }

    public MessageDeliveryAttempt(
        Guid tenantId,
        Guid conversationMessageId,
        Guid conversationChannelEndpointId,
        int attemptNumber,
        string deliveryStatus,
        DateTimeOffset attemptedAt,
        string? providerMessageId = null,
        int? httpStatusCode = null,
        string? errorCode = null,
        string? errorMessageRedacted = null,
        DateTimeOffset? nextRetryAt = null,
        DateTimeOffset? finalizedAt = null,
        bool isFinal = false,
        string? metadataJson = null)
    {
        if (tenantId == Guid.Empty)
        {
            throw new ArgumentException("TenantId is required.", nameof(tenantId));
        }

        if (conversationMessageId == Guid.Empty)
        {
            throw new ArgumentException("ConversationMessageId is required.", nameof(conversationMessageId));
        }

        if (conversationChannelEndpointId == Guid.Empty)
        {
            throw new ArgumentException("ConversationChannelEndpointId is required.", nameof(conversationChannelEndpointId));
        }

        if (attemptNumber < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(attemptNumber), "AttemptNumber must be greater than or equal to 1.");
        }

        var normalizedDeliveryStatus = deliveryStatus?.Trim();
        if (string.IsNullOrWhiteSpace(normalizedDeliveryStatus))
        {
            throw new ArgumentException("DeliveryStatus is required.", nameof(deliveryStatus));
        }

        if (!AllowedDeliveryStatuses.Contains(normalizedDeliveryStatus, StringComparer.Ordinal))
        {
            throw new ArgumentOutOfRangeException(nameof(deliveryStatus), $"DeliveryStatus must be one of: {string.Join(", ", AllowedDeliveryStatuses)}.");
        }

        if (isFinal && finalizedAt is null)
        {
            throw new ArgumentException("FinalizedAt is required when IsFinal is true.", nameof(finalizedAt));
        }

        if (!isFinal && finalizedAt is not null)
        {
            throw new ArgumentException("FinalizedAt must be null when IsFinal is false.", nameof(finalizedAt));
        }

        TenantId = tenantId;
        ConversationMessageId = conversationMessageId;
        ConversationChannelEndpointId = conversationChannelEndpointId;
        AttemptNumber = attemptNumber;
        ProviderMessageId = string.IsNullOrWhiteSpace(providerMessageId) ? null : providerMessageId.Trim();
        DeliveryStatus = normalizedDeliveryStatus;
        HttpStatusCode = httpStatusCode;
        ErrorCode = string.IsNullOrWhiteSpace(errorCode) ? null : errorCode.Trim();
        ErrorMessageRedacted = string.IsNullOrWhiteSpace(errorMessageRedacted) ? null : errorMessageRedacted.Trim();
        AttemptedAt = attemptedAt;
        NextRetryAt = nextRetryAt;
        FinalizedAt = finalizedAt;
        IsFinal = isFinal;
        MetadataJson = string.IsNullOrWhiteSpace(metadataJson) ? "{}" : metadataJson;
    }

    public static bool IsTerminalDeliveryStatus(string status)
    {
        if (string.IsNullOrWhiteSpace(status))
        {
            return false;
        }

        return TerminalDeliveryStatuses.Contains(status.Trim(), StringComparer.Ordinal);
    }

    public void RecordProviderSendResult(
        string deliveryStatus,
        DateTimeOffset attemptedAt,
        string? providerMessageId = null,
        int? httpStatusCode = null,
        string? errorCode = null,
        string? errorMessageRedacted = null,
        DateTimeOffset? nextRetryAt = null,
        DateTimeOffset? finalizedAt = null,
        bool isFinal = false,
        string? metadataJson = null)
    {
        var normalizedDeliveryStatus = deliveryStatus?.Trim();
        if (string.IsNullOrWhiteSpace(normalizedDeliveryStatus))
        {
            throw new ArgumentException("DeliveryStatus is required.", nameof(deliveryStatus));
        }

        if (!AllowedDeliveryStatuses.Contains(normalizedDeliveryStatus, StringComparer.Ordinal))
        {
            throw new ArgumentOutOfRangeException(nameof(deliveryStatus), $"DeliveryStatus must be one of: {string.Join(", ", AllowedDeliveryStatuses)}.");
        }

        if (isFinal && finalizedAt is null)
        {
            throw new ArgumentException("FinalizedAt is required when IsFinal is true.", nameof(finalizedAt));
        }

        if (!isFinal && finalizedAt is not null)
        {
            throw new ArgumentException("FinalizedAt must be null when IsFinal is false.", nameof(finalizedAt));
        }

        DeliveryStatus = normalizedDeliveryStatus;
        AttemptedAt = attemptedAt;
        ProviderMessageId = string.IsNullOrWhiteSpace(providerMessageId) ? null : providerMessageId.Trim();
        HttpStatusCode = httpStatusCode;
        ErrorCode = string.IsNullOrWhiteSpace(errorCode) ? null : errorCode.Trim();
        ErrorMessageRedacted = string.IsNullOrWhiteSpace(errorMessageRedacted) ? null : errorMessageRedacted.Trim();
        NextRetryAt = nextRetryAt;
        FinalizedAt = finalizedAt;
        IsFinal = isFinal;

        if (!string.IsNullOrWhiteSpace(metadataJson))
        {
            MetadataJson = metadataJson;
        }
    }

    public void FinalizeRetryScheduling(DateTimeOffset finalizedAt, string? metadataJson = null)
    {
        NextRetryAt = null;
        FinalizedAt = finalizedAt;
        IsFinal = true;

        if (!string.IsNullOrWhiteSpace(metadataJson))
        {
            MetadataJson = metadataJson;
        }
    }
}
