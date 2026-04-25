namespace ZawatSys.MicroLib.Communication.MessageCodes;

/// <summary>
/// Communication-specific business/error message codes.
/// </summary>
public static class CommunicationMessageCodes
{
    public const string STALE_CONTROL_CONFLICT = "COMMUNICATION.STALE_CONTROL_CONFLICT";
    public const string IDEMPOTENCY_CONFLICT = "COMMUNICATION.IDEMPOTENCY_CONFLICT";
    public const string REPLAY_REJECTED = "COMMUNICATION.REPLAY_REJECTED";
    public const string THROTTLED = "COMMUNICATION.THROTTLED";
    public const string UNAUTHORIZED = "COMMUNICATION.UNAUTHORIZED";
}
