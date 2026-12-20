using System.ComponentModel.DataAnnotations;
using GCTL.Core.Identity;

namespace GCTL.Api.Contracts;

/// <summary>Information required to create a user account.</summary>
public sealed record CreateUserRequest
{
    [Required, StringLength(256)]
    public required string UserName { get; init; }

    [Required, EmailAddress, StringLength(256)]
    public required string Email { get; init; }

    [Required, StringLength(100)]
    public required string DisplayName { get; init; }

    [StringLength(100)]
    public string? Department { get; init; }

    [StringLength(100)]
    public string? JobTitle { get; init; }

    [Required, StringLength(100, MinimumLength = 12)]
    public required string Password { get; init; }
}

/// <summary>Profile fields that can be changed for an existing user.</summary>
public sealed record UpdateUserRequest
{
    [Required, StringLength(100)]
    public required string DisplayName { get; init; }

    [StringLength(100)]
    public string? Department { get; init; }

    [StringLength(100)]
    public string? JobTitle { get; init; }
}

/// <summary>Account activation status to apply to a user.</summary>
public sealed record SetUserStatusRequest
{
    [Required]
    public required UserAccountStatus Status { get; init; }
}

/// <summary>Role identifier to assign to a user.</summary>
public sealed record AssignRoleRequest
{
    [Required]
    public required string RoleId { get; init; }
}

/// <summary>Role information required to create a role.</summary>
public sealed record CreateRoleRequest
{
    [Required, StringLength(100)]
    public required string Name { get; init; }
}

/// <summary>Updated name for a role.</summary>
public sealed record UpdateRoleRequest
{
    [Required, StringLength(100)]
    public required string Name { get; init; }
}

/// <summary>Activation state to apply to a role.</summary>
public sealed record SetRoleActiveRequest
{
    public bool IsActive { get; init; }
}

/// <summary>Permission identifier to assign to a role.</summary>
public sealed record AssignPermissionRequest
{
    [Required, StringLength(128)]
    public required string PermissionName { get; init; }
}

/// <summary>A permission definition available for role assignment.</summary>
public sealed record PermissionResponse(
    string Name,
    string Module,
    string Action,
    string Description);
