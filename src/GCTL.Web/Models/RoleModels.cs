using System.ComponentModel.DataAnnotations;
using GCTL.Core.Identity;
using GCTL.Core.Pagination;

namespace GCTL.Web.Models;

public sealed record RoleListViewModel(
    PaginationResponse<IdentityRoleProfile> RolesPage,
    string? SearchTerm,
    bool CanCreate,
    bool CanUpdate,
    bool CanDelete,
    bool CanAssignPermissions);

public sealed record RoleDetailsViewModel(
    IdentityRoleProfile Role,
    bool CanUpdate,
    bool CanDelete,
    bool CanAssignPermissions);

public sealed class RoleNameInputModel
{
    [Required, StringLength(100)]
    [Display(Name = "Role name")]
    public string Name { get; set; } = string.Empty;
}

public sealed class EditRoleInputModel
{
    [Required]
    public string Id { get; set; } = string.Empty;

    [Required, StringLength(100)]
    [Display(Name = "Role name")]
    public string Name { get; set; } = string.Empty;
}

public sealed record RoleDeleteViewModel(IdentityRoleProfile Role);

public sealed class SetRoleActiveInputModel
{
    [Required]
    public string Id { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}

public sealed record RolePermissionsViewModel(
    IdentityRoleProfile Role,
    IReadOnlyList<RolePermissionEntryViewModel> Permissions,
    bool CanEditPermissions);

public sealed record RolePermissionEntryViewModel(
    PermissionDefinition Permission,
    bool IsAssigned);
