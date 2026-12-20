using System.ComponentModel.DataAnnotations;
using GCTL.Core.Identity;

namespace GCTL.Web.Models;

public sealed class CreateUserInputModel
{
    [Required, StringLength(256)]
    [Display(Name = "Username")]
    public string UserName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(100)]
    [Display(Name = "Display name")]
    public string DisplayName { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Department { get; set; }

    [StringLength(100)]
    [Display(Name = "Job title")]
    public string? JobTitle { get; set; }

    [Required, StringLength(100, MinimumLength = 12)]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), Compare(nameof(Password))]
    [Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public sealed class EditUserInputModel
{
    [Required]
    public string Id { get; set; } = string.Empty;

    [Required, StringLength(100)]
    [Display(Name = "Display name")]
    public string DisplayName { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Department { get; set; }

    [StringLength(100)]
    [Display(Name = "Job title")]
    public string? JobTitle { get; set; }
}

public sealed record UserRoleOption(
    string Id,
    string Name,
    bool IsActive,
    bool IsAssigned,
    bool IsProtected);

public sealed record UserDetailsViewModel(
    IdentityUserProfile User,
    IReadOnlyList<UserRoleOption> Roles,
    bool CanUpdate,
    bool CanDelete,
    bool CanAssignRoles,
    bool IsCurrentUser);

public sealed record DeleteUserViewModel(IdentityUserProfile User);
