using System.Collections.ObjectModel;

namespace ZawatSys.MicroLib.Communication.Domain;

public static class ConversationControlReasonCodes
{
    public const string Takeover = "TAKEOVER";
    public const string SupervisorPause = "SUPERVISOR_PAUSE";
    public const string RiskEscalation = "RISK_ESCALATION";
    public const string Release = "RELEASE";
    public const string Resume = "RESUME";
    public const string Reassign = "REASSIGN";
    public const string Resolve = "RESOLVE";
    public const string Reopen = "REOPEN";
    public const string FirstHumanReply = "FIRST_HUMAN_REPLY";

    private static readonly ReadOnlyCollection<string> AllowedValues =
        new([
            Takeover,
            SupervisorPause,
            RiskEscalation,
            Release,
            Resume,
            Reassign,
            Resolve,
            Reopen,
            FirstHumanReply
        ]);

    private static readonly ReadOnlyCollection<string> AllowedPauseValues =
        new([SupervisorPause, RiskEscalation]);

    public static bool IsKnown(string? reasonCode)
    {
        var normalized = reasonCode?.Trim();
        return !string.IsNullOrWhiteSpace(normalized)
               && AllowedValues.Contains(normalized, StringComparer.Ordinal);
    }

    public static bool IsAllowedPauseReason(string? reasonCode)
    {
        var normalized = reasonCode?.Trim();
        return !string.IsNullOrWhiteSpace(normalized)
               && AllowedPauseValues.Contains(normalized, StringComparer.Ordinal);
    }
}
