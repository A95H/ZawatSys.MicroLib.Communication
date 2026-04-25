using System.Collections.ObjectModel;
using ZawatSys.MicroLib.Shared.Common.Models;

namespace ZawatSys.MicroLib.Communication.Domain.Entities;

public sealed class ConversationAssignment : TenantEntity
{
    public const string RoleOwner = "Owner";
    public const string RoleObserver = "Observer";

    private static readonly ReadOnlyCollection<string> AllowedRoles = new([RoleOwner, RoleObserver]);

    public Guid ConversationId { get; private set; }
    public ConversationSession Conversation { get; private set; } = null!;

    public Guid? AssignedToUserId { get; private set; }
    public string? AssignedQueueCode { get; private set; }
    public string AssignmentRole { get; private set; } = string.Empty;
    public Guid AssignedByUserId { get; private set; }
    public DateTimeOffset AssignedAt { get; private set; }
    public DateTimeOffset? ReleasedAt { get; private set; }
    public string? ReleaseReason { get; private set; }
    public bool IsActive { get; private set; }

    private ConversationAssignment()
    {
    }

    public ConversationAssignment(
        Guid tenantId,
        Guid conversationId,
        Guid? assignedToUserId,
        string? assignedQueueCode,
        string assignmentRole,
        Guid assignedByUserId,
        DateTimeOffset assignedAt,
        DateTimeOffset? releasedAt = null,
        string? releaseReason = null,
        bool isActive = true)
    {
        if (tenantId == Guid.Empty)
        {
            throw new ArgumentException("TenantId is required.", nameof(tenantId));
        }

        if (conversationId == Guid.Empty)
        {
            throw new ArgumentException("ConversationId is required.", nameof(conversationId));
        }

        if (assignedByUserId == Guid.Empty)
        {
            throw new ArgumentException("AssignedByUserId is required.", nameof(assignedByUserId));
        }

        var normalizedRole = assignmentRole?.Trim();
        if (string.IsNullOrWhiteSpace(normalizedRole))
        {
            throw new ArgumentException("AssignmentRole is required.", nameof(assignmentRole));
        }

        if (!AllowedRoles.Contains(normalizedRole, StringComparer.Ordinal))
        {
            throw new ArgumentOutOfRangeException(nameof(assignmentRole), $"AssignmentRole must be one of: {string.Join(", ", AllowedRoles)}.");
        }

        if (releasedAt is not null && isActive)
        {
            throw new ArgumentException("IsActive must be false when ReleasedAt is provided.", nameof(isActive));
        }

        if (releasedAt is null && !string.IsNullOrWhiteSpace(releaseReason))
        {
            throw new ArgumentException("ReleaseReason can only be provided when ReleasedAt is provided.", nameof(releaseReason));
        }

        TenantId = tenantId;
        ConversationId = conversationId;
        AssignedToUserId = assignedToUserId;
        AssignedQueueCode = string.IsNullOrWhiteSpace(assignedQueueCode) ? null : assignedQueueCode.Trim();
        AssignmentRole = normalizedRole;
        AssignedByUserId = assignedByUserId;
        AssignedAt = assignedAt;
        ReleasedAt = releasedAt;
        ReleaseReason = string.IsNullOrWhiteSpace(releaseReason) ? null : releaseReason.Trim();
        IsActive = isActive;
    }

    public void Release(DateTimeOffset releasedAt, string releaseReason)
    {
        if (!IsActive)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(releaseReason))
        {
            throw new ArgumentException("ReleaseReason is required.", nameof(releaseReason));
        }

        ReleasedAt = releasedAt;
        ReleaseReason = releaseReason.Trim();
        IsActive = false;
    }
}
