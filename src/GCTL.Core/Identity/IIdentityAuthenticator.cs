using GCTL.Core.Results;

namespace GCTL.Core.Identity;

public interface IIdentityAuthenticator
{
    Task<IdentityLoginOutcome> SignInAsync(
        string userName,
        string password,
        bool rememberMe,
        CancellationToken cancellationToken);

    Task SignOutAsync(CancellationToken cancellationToken);

    Task<Result> RefreshCurrentSignInAsync(CancellationToken cancellationToken);

    Task<IdentityUserProfile?> GetCurrentUserAsync(CancellationToken cancellationToken);
}
