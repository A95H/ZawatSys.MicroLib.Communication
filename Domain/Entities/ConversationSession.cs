using ZawatSys.MicroLib.Shared.Common.Models;

namespace ZawatSys.MicroLib.Communication.Domain.Entities;

public sealed class ConversationSession : TenantEntity
{
    public const string StatusOpen = "OPEN";
    public const string StatusResolved = "RESOLVED";
    public const string StatusClosed = "CLOSED";
    public const string StatusArchived = "ARCHIVED";

    private static readonly string[] AllowedStatuses = [StatusOpen, StatusResolved, StatusClosed, StatusArchived];

    public Guid ConversationChannelEndpointId { get; private set; }
    public ConversationChannelEndpoint ConversationChannelEndpoint { get; private set; } = null!;

    public Guid ExternalIdentityBindingId { get; private set; }
    public ExternalIdentityBinding ExternalIdentityBinding { get; private set; } = null!;

    public string Channel { get; private set; } = string.Empty;
    public string SessionStatus { get; private set; } = string.Empty;
    public string? Locale { get; private set; }

    public string? CurrentScenarioKey { get; private set; }
    public Guid? CurrentScenarioInstanceId { get; private set; }
    public string? CurrentScenarioStateCode { get; private set; }
    public string ScenarioSnapshotJson { get; private set; } = "{}";
    public Guid? CurrentPendingActionId { get; private set; }

    public DateTimeOffset OpenedAt { get; private set; }
    public DateTimeOffset? LastInboundMessageAt { get; private set; }
    public DateTimeOffset? LastOutboundMessageAt { get; private set; }
    public DateTimeOffset? LastUserMessageAt { get; private set; }
    public DateTimeOffset? LastHumanMessageAt { get; private set; }
    public DateTimeOffset? LastAIMessageAt { get; private set; }
    public long LastMessageSequence { get; private set; }

    public DateTimeOffset? ResolvedAt { get; private set; }
    public DateTimeOffset? ClosedAt { get; private set; }
    public string? ResolutionCode { get; private set; }

    public long IntegrationVersion { get; private set; }

    private ConversationSession()
    {
    }

    public ConversationSession(
        Guid tenantId,
        Guid conversationChannelEndpointId,
        Guid externalIdentityBindingId,
        string channel,
        string sessionStatus,
        DateTimeOffset openedAt,
        string? locale = null,
        string? currentScenarioKey = null,
        Guid? currentScenarioInstanceId = null,
        string? currentScenarioStateCode = null,
        string? scenarioSnapshotJson = null,
        Guid? currentPendingActionId = null,
        DateTimeOffset? lastInboundMessageAt = null,
        DateTimeOffset? lastOutboundMessageAt = null,
        DateTimeOffset? lastUserMessageAt = null,
        DateTimeOffset? lastHumanMessageAt = null,
        DateTimeOffset? lastAIMessageAt = null,
        long lastMessageSequence = 0,
        DateTimeOffset? resolvedAt = null,
        DateTimeOffset? closedAt = null,
        string? resolutionCode = null,
        long integrationVersion = 1)
    {
        if (tenantId == Guid.Empty)
        {
            throw new ArgumentException("TenantId is required.", nameof(tenantId));
        }

        if (conversationChannelEndpointId == Guid.Empty)
        {
            throw new ArgumentException("ConversationChannelEndpointId is required.", nameof(conversationChannelEndpointId));
        }

        if (externalIdentityBindingId == Guid.Empty)
        {
            throw new ArgumentException("ExternalIdentityBindingId is required.", nameof(externalIdentityBindingId));
        }

        if (string.IsNullOrWhiteSpace(channel))
        {
            throw new ArgumentException("Channel is required.", nameof(channel));
        }

        if (string.IsNullOrWhiteSpace(sessionStatus))
        {
            throw new ArgumentException("SessionStatus is required.", nameof(sessionStatus));
        }

        var normalizedStatus = sessionStatus.Trim();
        if (!AllowedStatuses.Contains(normalizedStatus, StringComparer.Ordinal))
        {
            throw new ArgumentOutOfRangeException(nameof(sessionStatus), $"SessionStatus must be one of: {string.Join(", ", AllowedStatuses)}.");
        }

        if (lastMessageSequence < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(lastMessageSequence), "LastMessageSequence must be greater than or equal to 0.");
        }

        if (integrationVersion <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(integrationVersion), "IntegrationVersion must be greater than 0.");
        }

        TenantId = tenantId;
        ConversationChannelEndpointId = conversationChannelEndpointId;
        ExternalIdentityBindingId = externalIdentityBindingId;
        Channel = channel.Trim();
        SessionStatus = normalizedStatus;
        Locale = string.IsNullOrWhiteSpace(locale) ? null : locale.Trim();
        CurrentScenarioKey = string.IsNullOrWhiteSpace(currentScenarioKey) ? null : currentScenarioKey.Trim();
        CurrentScenarioInstanceId = currentScenarioInstanceId;
        CurrentScenarioStateCode = string.IsNullOrWhiteSpace(currentScenarioStateCode) ? null : currentScenarioStateCode.Trim();
        ScenarioSnapshotJson = string.IsNullOrWhiteSpace(scenarioSnapshotJson) ? "{}" : scenarioSnapshotJson;
        CurrentPendingActionId = currentPendingActionId;
        OpenedAt = openedAt;
        LastInboundMessageAt = lastInboundMessageAt;
        LastOutboundMessageAt = lastOutboundMessageAt;
        LastUserMessageAt = lastUserMessageAt;
        LastHumanMessageAt = lastHumanMessageAt;
        LastAIMessageAt = lastAIMessageAt;
        LastMessageSequence = lastMessageSequence;
        ResolvedAt = resolvedAt;
        ClosedAt = closedAt;
        ResolutionCode = string.IsNullOrWhiteSpace(resolutionCode) ? null : resolutionCode.Trim();
        IntegrationVersion = integrationVersion;
    }

    public void MarkResolved(string resolutionCode, DateTimeOffset occurredAt)
    {
        if (!string.Equals(SessionStatus, StatusOpen, StringComparison.Ordinal))
        {
            throw new InvalidOperationException($"Conversation session can only transition to {StatusResolved} from {StatusOpen}.");
        }

        if (string.IsNullOrWhiteSpace(resolutionCode))
        {
            throw new ArgumentException("ResolutionCode is required.", nameof(resolutionCode));
        }

        SessionStatus = StatusResolved;
        ResolvedAt = occurredAt;
        ResolutionCode = resolutionCode.Trim();
    }

    public void Reopen(string reopenReason)
    {
        if (!string.Equals(SessionStatus, StatusResolved, StringComparison.Ordinal))
        {
            throw new InvalidOperationException($"Conversation session can only transition to {StatusOpen} from {StatusResolved}.");
        }

        if (string.IsNullOrWhiteSpace(reopenReason))
        {
            throw new ArgumentException("ReopenReason is required.", nameof(reopenReason));
        }

        SessionStatus = StatusOpen;
        ResolvedAt = null;
        ResolutionCode = null;
    }

    public void RecordInboundMessage(DateTimeOffset occurredAt, long sequence)
    {
        if (!string.Equals(SessionStatus, StatusOpen, StringComparison.Ordinal))
        {
            throw new InvalidOperationException($"Inbound messages can only be appended to {StatusOpen} sessions.");
        }

        if (sequence <= LastMessageSequence)
        {
            throw new ArgumentOutOfRangeException(nameof(sequence), "Sequence must be greater than the current LastMessageSequence.");
        }

        LastMessageSequence = sequence;
        LastInboundMessageAt = occurredAt;
        LastUserMessageAt = occurredAt;
    }

    public long AllocateNextInboundSequence(DateTimeOffset occurredAt)
    {
        var nextSequence = LastMessageSequence + 1;
        RecordInboundMessage(occurredAt, nextSequence);
        return nextSequence;
    }

    public void RecordOutboundMessage(DateTimeOffset occurredAt, long sequence, string senderType)
    {
        if (!string.Equals(SessionStatus, StatusOpen, StringComparison.Ordinal))
        {
            throw new InvalidOperationException($"Outbound messages can only be appended to {StatusOpen} sessions.");
        }

        if (sequence <= LastMessageSequence)
        {
            throw new ArgumentOutOfRangeException(nameof(sequence), "Sequence must be greater than the current LastMessageSequence.");
        }

        if (string.IsNullOrWhiteSpace(senderType))
        {
            throw new ArgumentException("SenderType is required.", nameof(senderType));
        }

        LastMessageSequence = sequence;
        LastOutboundMessageAt = occurredAt;

        if (string.Equals(senderType.Trim(), ConversationMessage.SenderTypeAi, StringComparison.Ordinal))
        {
            LastAIMessageAt = occurredAt;
            return;
        }

        if (string.Equals(senderType.Trim(), ConversationMessage.SenderTypeHuman, StringComparison.Ordinal))
        {
            LastHumanMessageAt = occurredAt;
        }
    }
}
