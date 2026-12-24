namespace GCTL.Core.Identity;

public sealed record NewIdentityUser(
    string UserName,
    string Email,
    string DisplayName,
    string? Department,
    string? JobTitle,
    string Password);
