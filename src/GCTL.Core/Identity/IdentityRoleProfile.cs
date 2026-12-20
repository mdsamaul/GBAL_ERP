namespace GCTL.Core.Identity;

public sealed record IdentityRoleProfile(
    string Id,
    string Name,
    bool IsActive,
    bool IsSystemRole,
    bool IsProtected,
    IReadOnlyList<string> Permissions);
