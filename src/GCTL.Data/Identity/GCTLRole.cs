using GCTL.Core.Metadata;
using Microsoft.AspNetCore.Identity;

namespace GCTL.Data.Identity;

public sealed class GCTLRole : IdentityRole, IAuditableEntity<string>
{
    public bool IsSystemRole { get; set; }
    public bool IsProtected { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset? UpdatedAtUtc { get; set; }
    public string? CreatedBy { get; set; }
    public string? UpdatedBy { get; set; }
}
