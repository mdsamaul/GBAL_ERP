namespace GCTL.Core.Identity;

public sealed record IdentityUserProfile(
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
