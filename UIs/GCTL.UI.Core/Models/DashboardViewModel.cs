using GCTL.Core.Auditing;

namespace GCTL.UI.Core.Models;

public sealed record DashboardViewModel(
    long? TotalUsers,
    long? ActiveUsers,
    long? InactiveUsers,
    long? PendingUsers,
    long? TotalRoles,
    IReadOnlyList<AuditEventSummary> RecentAuditEvents,
    bool CanCreateUsers,
    bool CanCreateRoles,
    bool CanViewAudit);
