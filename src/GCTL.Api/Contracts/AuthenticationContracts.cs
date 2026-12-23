using System.ComponentModel.DataAnnotations;
using GCTL.Core.Identity;

namespace GCTL.Api.Contracts;

/// <summary>Credentials used to create an authenticated API cookie session.</summary>
public sealed record LoginRequest
{
    [Required, StringLength(256)]
    public required string UserName { get; init; }

    [Required, StringLength(100)]
    public required string Password { get; init; }

    public bool RememberMe { get; init; }
}

/// <summary>Identity email confirmation token received through a trusted delivery channel.</summary>
public sealed record ConfirmEmailRequest
{
    [Required]
    public required string UserId { get; init; }

    [Required, StringLength(2048)]
    public required string Token { get; init; }
}

/// <summary>Requests a confirmation or password-reset email for an address.</summary>
public sealed record AccountEmailRequest
{
    [Required, EmailAddress, StringLength(256)]
    public required string Email { get; init; }
}

/// <summary>Resets a password with a token delivered to the account email address.</summary>
public sealed record ResetPasswordRequest
{
    [Required]
    public required string UserId { get; init; }

    [Required, StringLength(2048)]
    public required string Token { get; init; }

    [Required, StringLength(100, MinimumLength = 12)]
    public required string NewPassword { get; init; }
}

/// <summary>Generic response that does not reveal whether an account exists.</summary>
public sealed record AccountEmailRequestAcceptedResponse(string Message);

/// <summary>Current and replacement credentials for the authenticated user.</summary>
public sealed record ChangePasswordRequest
{
    [Required, StringLength(100)]
    public required string CurrentPassword { get; init; }

    [Required, StringLength(100, MinimumLength = 12)]
    public required string NewPassword { get; init; }
}

/// <summary>Anti-forgery request token required for state-changing API requests.</summary>
public sealed record CsrfTokenResponse(string RequestToken);

/// <summary>Safe representation of the authenticated user's account.</summary>
public sealed record AuthenticatedUserResponse(
    string Id,
    string UserName,
    string DisplayName,
    UserAccountStatus Status,
    IReadOnlyList<string> Roles);

/// <summary>Safe representation of an identity user returned by the API.</summary>
public sealed record UserResponse(
    string Id,
    string UserName,
    string Email,
    string? DisplayName,
    string? Department,
    string? JobTitle,
    UserAccountStatus Status,
    bool EmailConfirmed,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? UpdatedAtUtc,
    IReadOnlyList<string> Roles);

/// <summary>Safe representation of an identity role returned by the API.</summary>
public sealed record RoleResponse(
    string Id,
    string Name,
    bool IsActive,
    bool IsSystemRole,
    bool IsProtected,
    IReadOnlyList<string> Permissions);

/// <summary>Pagination and sort options for API list requests.</summary>
public sealed record PaginationQuery
{
    [Range(1, int.MaxValue)]
    public int PageNumber { get; init; } = 1;

    [Range(1, 100)]
    public int PageSize { get; init; } = 20;

    [StringLength(128)]
    public string? SearchTerm { get; init; }

    [StringLength(64)]
    public string? SortColumn { get; init; }

    [RegularExpression("^(asc|desc)$", MatchTimeoutInMilliseconds = 100)]
    public string SortOrder { get; init; } = "desc";

    public GCTL.Core.Pagination.PaginationRequest ToRequest() =>
        new(PageNumber, PageSize, SearchTerm, SortColumn, SortOrder);
}
