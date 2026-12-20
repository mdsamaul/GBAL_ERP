namespace GCTL.Core.Identity;

public sealed record UpdateIdentityUser(
    string DisplayName,
    string? Department,
    string? JobTitle);
