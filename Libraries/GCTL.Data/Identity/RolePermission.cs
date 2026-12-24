namespace GCTL.Data.Identity;

public sealed class RolePermission
{
    public required string RoleId { get; set; }
    public required string PermissionName { get; set; }
}
