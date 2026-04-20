using ZawatSys.MicroLib.Shared.Common.Models;

namespace ZawatSys.MicroLib.Communication.Domain.Entities;

public sealed class ConversationSession : TenantEntity
{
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
        SessionStatus = sessionStatus.Trim();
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
}
