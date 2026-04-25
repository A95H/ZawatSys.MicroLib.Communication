using System.Collections.ObjectModel;
using ZawatSys.MicroLib.Shared.Common.Models;

namespace ZawatSys.MicroLib.Communication.Domain.Entities;

public sealed class ConversationMessage : TenantEntity
{
    public const string DirectionInbound = "INBOUND";
    public const string DirectionOutbound = "OUTBOUND";
    public const string DirectionInternal = "INTERNAL";

    public const string SenderTypeUser = "USER";
    public const string SenderTypeAi = "AI";
    public const string SenderTypeHuman = "HUMAN";
    public const string SenderTypeSystem = "SYSTEM";

    public const string MessageKindText = "TEXT";
    public const string MessageKindMedia = "MEDIA";
    public const string MessageKindButtonReply = "BUTTON_REPLY";
    public const string MessageKindCommand = "COMMAND";
    public const string MessageKindSystemNotice = "SYSTEM_NOTICE";
    public const string MessageKindSuggestion = "SUGGESTION";

    private static readonly ReadOnlyCollection<string> AllowedDirections =
        new([DirectionInbound, DirectionOutbound, DirectionInternal]);

    private static readonly ReadOnlyCollection<string> AllowedSenderTypes =
        new([SenderTypeUser, SenderTypeAi, SenderTypeHuman, SenderTypeSystem]);

    private static readonly ReadOnlyCollection<string> AllowedMessageKinds =
        new([MessageKindText, MessageKindMedia, MessageKindButtonReply, MessageKindCommand, MessageKindSystemNotice, MessageKindSuggestion]);

    public Guid ConversationId { get; private set; }
    public ConversationSession Conversation { get; private set; } = null!;

    public Guid ConversationChannelEndpointId { get; private set; }
    public ConversationChannelEndpoint ConversationChannelEndpoint { get; private set; } = null!;

    public long Sequence { get; private set; }
    public string Channel { get; private set; } = string.Empty;
    public string Direction { get; private set; } = string.Empty;
    public string SenderType { get; private set; } = string.Empty;
    public Guid? SenderUserId { get; private set; }
    public string? SenderDisplayName { get; private set; }
    public string MessageKind { get; private set; } = string.Empty;
    public string? ProviderMessageId { get; private set; }
    public string? ProviderCorrelationKey { get; private set; }
    public Guid? ReplyToMessageId { get; private set; }
    public string? TextNormalized { get; private set; }
    public string? TextRedacted { get; private set; }
    public string MetadataJson { get; private set; } = "{}";
    public bool IsInternalOnly { get; private set; }
    public Guid? RelatedPendingActionId { get; private set; }
    public Guid? RelatedAIRequestId { get; private set; }
    public DateTimeOffset OccurredAt { get; private set; }
    public DateTimeOffset? ProcessedAt { get; private set; }

    private ConversationMessage()
    {
    }

    public ConversationMessage(
        Guid tenantId,
        Guid conversationId,
        Guid conversationChannelEndpointId,
        long sequence,
        string channel,
        string direction,
        string senderType,
        string messageKind,
        DateTimeOffset occurredAt,
        Guid? senderUserId = null,
        string? senderDisplayName = null,
        string? providerMessageId = null,
        string? providerCorrelationKey = null,
        Guid? replyToMessageId = null,
        string? textNormalized = null,
        string? textRedacted = null,
        string? metadataJson = null,
        bool isInternalOnly = false,
        Guid? relatedPendingActionId = null,
        Guid? relatedAiRequestId = null,
        DateTimeOffset? processedAt = null)
    {
        if (tenantId == Guid.Empty)
        {
            throw new ArgumentException("TenantId is required.", nameof(tenantId));
        }

        if (conversationId == Guid.Empty)
        {
            throw new ArgumentException("ConversationId is required.", nameof(conversationId));
        }

        if (conversationChannelEndpointId == Guid.Empty)
        {
            throw new ArgumentException("ConversationChannelEndpointId is required.", nameof(conversationChannelEndpointId));
        }

        if (sequence < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(sequence), "Sequence must be greater than or equal to 0.");
        }

        if (string.IsNullOrWhiteSpace(channel))
        {
            throw new ArgumentException("Channel is required.", nameof(channel));
        }

        var normalizedDirection = direction?.Trim();
        if (string.IsNullOrWhiteSpace(normalizedDirection))
        {
            throw new ArgumentException("Direction is required.", nameof(direction));
        }

        if (!AllowedDirections.Contains(normalizedDirection, StringComparer.Ordinal))
        {
            throw new ArgumentOutOfRangeException(nameof(direction), $"Direction must be one of: {string.Join(", ", AllowedDirections)}.");
        }

        var normalizedSenderType = senderType?.Trim();
        if (string.IsNullOrWhiteSpace(normalizedSenderType))
        {
            throw new ArgumentException("SenderType is required.", nameof(senderType));
        }

        if (!AllowedSenderTypes.Contains(normalizedSenderType, StringComparer.Ordinal))
        {
            throw new ArgumentOutOfRangeException(nameof(senderType), $"SenderType must be one of: {string.Join(", ", AllowedSenderTypes)}.");
        }

        var normalizedMessageKind = messageKind?.Trim();
        if (string.IsNullOrWhiteSpace(normalizedMessageKind))
        {
            throw new ArgumentException("MessageKind is required.", nameof(messageKind));
        }

        if (!AllowedMessageKinds.Contains(normalizedMessageKind, StringComparer.Ordinal))
        {
            throw new ArgumentOutOfRangeException(nameof(messageKind), $"MessageKind must be one of: {string.Join(", ", AllowedMessageKinds)}.");
        }

        TenantId = tenantId;
        ConversationId = conversationId;
        ConversationChannelEndpointId = conversationChannelEndpointId;
        Sequence = sequence;
        Channel = channel.Trim();
        Direction = normalizedDirection;
        SenderType = normalizedSenderType;
        SenderUserId = senderUserId;
        SenderDisplayName = string.IsNullOrWhiteSpace(senderDisplayName) ? null : senderDisplayName.Trim();
        MessageKind = normalizedMessageKind;
        ProviderMessageId = string.IsNullOrWhiteSpace(providerMessageId) ? null : providerMessageId.Trim();
        ProviderCorrelationKey = string.IsNullOrWhiteSpace(providerCorrelationKey) ? null : providerCorrelationKey.Trim();
        ReplyToMessageId = replyToMessageId;
        TextNormalized = textNormalized;
        TextRedacted = textRedacted;
        MetadataJson = string.IsNullOrWhiteSpace(metadataJson) ? "{}" : metadataJson;
        IsInternalOnly = isInternalOnly;
        RelatedPendingActionId = relatedPendingActionId;
        RelatedAIRequestId = relatedAiRequestId;
        OccurredAt = occurredAt;
        ProcessedAt = processedAt;
    }

    public void RecordProviderMessageId(string providerMessageId)
    {
        if (string.IsNullOrWhiteSpace(providerMessageId))
        {
            throw new ArgumentException("ProviderMessageId is required.", nameof(providerMessageId));
        }

        ProviderMessageId = providerMessageId.Trim();
    }
}
