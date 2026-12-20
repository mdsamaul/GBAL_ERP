namespace GCTL.Data.Identity;

public sealed class PermissionEntity
{
    public required string Name { get; set; }
    public required string Module { get; set; }
    public required string Action { get; set; }
    public required string Description { get; set; }
    public bool IsSystem { get; set; }
}
