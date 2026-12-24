using GCTL.Core.Identity;
using GCTL.Core.Results;

namespace GCTL.Service.Identity;

public interface IAuthenticationService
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
