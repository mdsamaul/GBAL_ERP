namespace GCTL.Core.Identity;

public sealed record IdentityLoginOutcome(
    IdentityLoginStatus Status,
    IdentityUserProfile? User = null);
