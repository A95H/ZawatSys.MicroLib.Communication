using System.Collections.ObjectModel;
using ZawatSys.MicroLib.Shared.Common.Models;

namespace ZawatSys.MicroLib.Communication.Domain.Entities;

public sealed class ConversationControlTransition : TenantEntity
{
    public const string ModeAiActive = "AI_ACTIVE";
    public const string ModeHumanActive = "HUMAN_ACTIVE";
    public const string ModeAiPaused = "AI_PAUSED";
    public const string ModeResolved = "RESOLVED";

    public const string TriggeredByTypeUser = "USER";
    public const string TriggeredByTypeHuman = "HUMAN";
    public const string TriggeredByTypeAi = "AI";
    public const string TriggeredByTypeSystem = "SYSTEM";
    public const string TriggeredByTypePolicy = "POLICY";

    private static readonly ReadOnlyCollection<string> AllowedModes =
        new([ModeAiActive, ModeHumanActive, ModeAiPaused, ModeResolved]);

    private static readonly ReadOnlyCollection<string> AllowedTriggeredByTypes =
        new([TriggeredByTypeUser, TriggeredByTypeHuman, TriggeredByTypeAi, TriggeredByTypeSystem, TriggeredByTypePolicy]);

    public Guid ConversationId { get; private set; }
    public ConversationSession Conversation { get; private set; } = null!;

    public string? PreviousMode { get; private set; }
    public string NewMode { get; private set; } = string.Empty;
    public string TransitionReason { get; private set; } = string.Empty;
    public string TriggeredByType { get; private set; } = string.Empty;
    public Guid? TriggeredByUserId { get; private set; }
    public Guid? RelatedMessageId { get; private set; }
    public Guid? RelatedAIRequestId { get; private set; }
    public string? NoteRedacted { get; private set; }
    public long ControlVersion { get; private set; }
    public DateTimeOffset OccurredAt { get; private set; }

    private ConversationControlTransition()
    {
    }

    public ConversationControlTransition(
        Guid tenantId,
        Guid conversationId,
        string? previousMode,
        string newMode,
        string transitionReason,
        string triggeredByType,
        long controlVersion,
        DateTimeOffset occurredAt,
        Guid? triggeredByUserId = null,
        Guid? relatedMessageId = null,
        Guid? relatedAiRequestId = null,
        string? noteRedacted = null)
    {
        if (tenantId == Guid.Empty)
        {
            throw new ArgumentException("TenantId is required.", nameof(tenantId));
        }

        if (conversationId == Guid.Empty)
        {
            throw new ArgumentException("ConversationId is required.", nameof(conversationId));
        }

        var normalizedPreviousMode = NormalizeMode(previousMode, nameof(previousMode), allowNull: true);
        var normalizedNewMode = NormalizeMode(newMode, nameof(newMode), allowNull: false);

        var normalizedTransitionReason = transitionReason?.Trim();
        if (string.IsNullOrWhiteSpace(normalizedTransitionReason))
        {
            throw new ArgumentException("TransitionReason is required.", nameof(transitionReason));
        }

        var normalizedTriggeredByType = triggeredByType?.Trim();
        if (string.IsNullOrWhiteSpace(normalizedTriggeredByType))
        {
            throw new ArgumentException("TriggeredByType is required.", nameof(triggeredByType));
        }

        if (!AllowedTriggeredByTypes.Contains(normalizedTriggeredByType, StringComparer.Ordinal))
        {
            throw new ArgumentOutOfRangeException(nameof(triggeredByType), $"TriggeredByType must be one of: {string.Join(", ", AllowedTriggeredByTypes)}.");
        }

        if (controlVersion <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(controlVersion), "ControlVersion must be greater than 0.");
        }

        TenantId = tenantId;
        ConversationId = conversationId;
        PreviousMode = normalizedPreviousMode;
        NewMode = normalizedNewMode!;
        TransitionReason = normalizedTransitionReason;
        TriggeredByType = normalizedTriggeredByType;
        TriggeredByUserId = triggeredByUserId;
        RelatedMessageId = relatedMessageId;
        RelatedAIRequestId = relatedAiRequestId;
        NoteRedacted = string.IsNullOrWhiteSpace(noteRedacted) ? null : noteRedacted.Trim();
        ControlVersion = controlVersion;
        OccurredAt = occurredAt;
    }

    private static string? NormalizeMode(string? mode, string argumentName, bool allowNull)
    {
        var normalizedMode = mode?.Trim();
        if (string.IsNullOrWhiteSpace(normalizedMode))
        {
            if (allowNull)
            {
                return null;
            }

            throw new ArgumentException("Mode is required.", argumentName);
        }

        if (!AllowedModes.Contains(normalizedMode, StringComparer.Ordinal))
        {
            throw new ArgumentOutOfRangeException(argumentName, $"Mode must be one of: {string.Join(", ", AllowedModes)}.");
        }

        return normalizedMode;
    }
}
