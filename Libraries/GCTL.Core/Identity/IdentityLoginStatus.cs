namespace GCTL.Core.Identity;

public enum IdentityLoginStatus
{
    Succeeded,
    InvalidCredentials,
    LockedOut,
    Inactive,
    EmailConfirmationRequired
}
