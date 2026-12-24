using GCTL.Core.Identity;
using GCTL.Core.Results;

namespace GCTL.Service.Identity;

internal sealed class AuthenticationService(IIdentityAuthenticator authenticator)
    : IAuthenticationService
{
    public Task<IdentityLoginOutcome> SignInAsync(
        string userName,
        string password,
        bool rememberMe,
        CancellationToken cancellationToken) =>
        authenticator.SignInAsync(userName, password, rememberMe, cancellationToken);

    public Task SignOutAsync(CancellationToken cancellationToken) =>
        authenticator.SignOutAsync(cancellationToken);

    public Task<Result> RefreshCurrentSignInAsync(CancellationToken cancellationToken) =>
        authenticator.RefreshCurrentSignInAsync(cancellationToken);

    public Task<IdentityUserProfile?> GetCurrentUserAsync(CancellationToken cancellationToken) =>
        authenticator.GetCurrentUserAsync(cancellationToken);
}
