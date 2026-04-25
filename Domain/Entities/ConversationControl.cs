using System.Collections.ObjectModel;
using ZawatSys.MicroLib.Shared.Common.Models;

namespace ZawatSys.MicroLib.Communication.Domain.Entities;

public sealed class ConversationControl : TenantEntity
{
    public const string ModeAiActive = "AI_ACTIVE";
    public const string ModeHumanActive = "HUMAN_ACTIVE";
    public const string ModeAiPaused = "AI_PAUSED";

    private static readonly ReadOnlyCollection<string> AllowedModes = new([ModeAiActive, ModeHumanActive, ModeAiPaused]);

    public Guid ConversationId { get; private set; }
    public ConversationSession Conversation { get; private set; } = null!;

    public string Mode { get; private set; } = string.Empty;
    public Guid? AssignedToUserId { get; private set; }
    public string? AssignedQueueCode { get; private set; }
    public string? HandoffReason { get; private set; }
    public string? PauseReason { get; private set; }

    public DateTimeOffset? LastUserActivityAt { get; private set; }
    public DateTimeOffset? LastHumanActivityAt { get; private set; }
    public DateTimeOffset? LastAIActivityAt { get; private set; }
    public DateTimeOffset? LastTakenOverAt { get; private set; }
    public DateTimeOffset? LastResumedAt { get; private set; }

    public long IntegrationVersion { get; private set; }

    private ConversationControl()
    {
    }

    public ConversationControl(
        Guid tenantId,
        Guid conversationId,
        string mode,
        long integrationVersion = 1,
        Guid? assignedToUserId = null,
        string? assignedQueueCode = null,
        string? handoffReason = null,
        string? pauseReason = null,
        DateTimeOffset? lastUserActivityAt = null,
        DateTimeOffset? lastHumanActivityAt = null,
        DateTimeOffset? lastAiActivityAt = null,
        DateTimeOffset? lastTakenOverAt = null,
        DateTimeOffset? lastResumedAt = null)
    {
        if (tenantId == Guid.Empty)
        {
            throw new ArgumentException("TenantId is required.", nameof(tenantId));
        }

        if (conversationId == Guid.Empty)
        {
            throw new ArgumentException("ConversationId is required.", nameof(conversationId));
        }

        var normalizedMode = mode?.Trim();
        if (string.IsNullOrWhiteSpace(normalizedMode))
        {
            throw new ArgumentException("Mode is required.", nameof(mode));
        }

        if (!AllowedModes.Contains(normalizedMode, StringComparer.Ordinal))
        {
            throw new ArgumentOutOfRangeException(nameof(mode), $"Mode must be one of: {string.Join(", ", AllowedModes)}.");
        }

        if (integrationVersion <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(integrationVersion), "IntegrationVersion must be greater than 0.");
        }

        TenantId = tenantId;
        ConversationId = conversationId;
        Mode = normalizedMode;
        IntegrationVersion = integrationVersion;
        AssignedToUserId = assignedToUserId;
        AssignedQueueCode = string.IsNullOrWhiteSpace(assignedQueueCode) ? null : assignedQueueCode.Trim();
        HandoffReason = string.IsNullOrWhiteSpace(handoffReason) ? null : handoffReason.Trim();
        PauseReason = string.IsNullOrWhiteSpace(pauseReason) ? null : pauseReason.Trim();
        LastUserActivityAt = lastUserActivityAt;
        LastHumanActivityAt = lastHumanActivityAt;
        LastAIActivityAt = lastAiActivityAt;
        LastTakenOverAt = lastTakenOverAt;
        LastResumedAt = lastResumedAt;
    }

    public bool TryAdvanceIntegrationVersion(long expectedVersion)
    {
        if (expectedVersion <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(expectedVersion), "Expected version must be greater than 0.");
        }

        if (IntegrationVersion != expectedVersion)
        {
            return false;
        }

        IntegrationVersion++;
        return true;
    }

    public bool HasVersionConflict(long expectedVersion)
    {
        if (expectedVersion <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(expectedVersion), "Expected version must be greater than 0.");
        }

        return IntegrationVersion != expectedVersion;
    }

    public void SetHumanActive(Guid? assignedToUserId, string? assignedQueueCode, string handoffReason, DateTimeOffset occurredAt)
    {
        if (!string.Equals(Mode, ModeAiActive, StringComparison.Ordinal))
        {
            throw new InvalidOperationException($"Conversation can only transition to {ModeHumanActive} from {ModeAiActive}.");
        }

        if (string.IsNullOrWhiteSpace(handoffReason))
        {
            throw new ArgumentException("HandoffReason is required.", nameof(handoffReason));
        }

        Mode = ModeHumanActive;
        AssignedToUserId = assignedToUserId;
        AssignedQueueCode = string.IsNullOrWhiteSpace(assignedQueueCode) ? null : assignedQueueCode.Trim();
        HandoffReason = handoffReason.Trim();
        PauseReason = null;
        LastTakenOverAt = occurredAt;
        LastHumanActivityAt = occurredAt;
    }

    public void SetAiPaused(string pauseReason, DateTimeOffset occurredAt)
    {
        if (!string.Equals(Mode, ModeAiActive, StringComparison.Ordinal))
        {
            throw new InvalidOperationException($"Conversation can only transition to {ModeAiPaused} from {ModeAiActive}.");
        }

        if (string.IsNullOrWhiteSpace(pauseReason))
        {
            throw new ArgumentException("PauseReason is required.", nameof(pauseReason));
        }

        Mode = ModeAiPaused;
        PauseReason = pauseReason.Trim();
        LastAIActivityAt = occurredAt;
    }

    public void SetAiActive(string resumeReason, DateTimeOffset occurredAt)
    {
        if (!string.Equals(Mode, ModeAiPaused, StringComparison.Ordinal))
        {
            throw new InvalidOperationException($"Conversation can only transition to {ModeAiActive} from {ModeAiPaused}.");
        }

        if (string.IsNullOrWhiteSpace(resumeReason))
        {
            throw new ArgumentException("ResumeReason is required.", nameof(resumeReason));
        }

        Mode = ModeAiActive;
        PauseReason = null;
        LastResumedAt = occurredAt;
        LastAIActivityAt = occurredAt;
    }

    public void ReleaseToAiPaused(string releaseReason, DateTimeOffset occurredAt)
    {
        if (!string.Equals(Mode, ModeHumanActive, StringComparison.Ordinal))
        {
            throw new InvalidOperationException($"Conversation can only transition to {ModeAiPaused} from {ModeHumanActive}.");
        }

        if (string.IsNullOrWhiteSpace(releaseReason))
        {
            throw new ArgumentException("ReleaseReason is required.", nameof(releaseReason));
        }

        Mode = ModeAiPaused;
        AssignedToUserId = null;
        AssignedQueueCode = null;
        PauseReason = releaseReason.Trim();
        LastHumanActivityAt = occurredAt;
    }

    public void ReassignHumanOwner(Guid assignedToUserId, string? assignedQueueCode, DateTimeOffset occurredAt)
    {
        if (!string.Equals(Mode, ModeHumanActive, StringComparison.Ordinal))
        {
            throw new InvalidOperationException($"Conversation can only be reassigned while in {ModeHumanActive} mode.");
        }

        if (assignedToUserId == Guid.Empty)
        {
            throw new ArgumentException("AssignedToUserId is required.", nameof(assignedToUserId));
        }

        AssignedToUserId = assignedToUserId;
        AssignedQueueCode = string.IsNullOrWhiteSpace(assignedQueueCode) ? null : assignedQueueCode.Trim();
        LastHumanActivityAt = occurredAt;
    }
}
