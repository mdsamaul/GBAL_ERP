using GCTL.Core.Identity;
using GCTL.Core.Metadata;
using Microsoft.AspNetCore.Identity;

namespace GCTL.Data.Identity;

public sealed class GCTLUser : IdentityUser, IAuditableEntity<string>
{
    public string? DisplayName { get; set; }
    public string? Department { get; set; }
    public string? JobTitle { get; set; }
    public UserAccountStatus Status { get; set; } = UserAccountStatus.PendingActivation;
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }
}
