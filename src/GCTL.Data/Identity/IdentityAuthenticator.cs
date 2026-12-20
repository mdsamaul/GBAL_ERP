using GCTL.Core.Identity;
using GCTL.Core.Errors;
using GCTL.Core.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace GCTL.Data.Identity;

internal sealed class IdentityAuthenticator(
    UserManager<GCTLUser> userManager,
    SignInManager<GCTLUser> signInManager,
    IHttpContextAccessor httpContextAccessor)
    : IIdentityAuthenticator
{
    public async Task<IdentityLoginOutcome> SignInAsync(
        string userName,
        string password,
        bool rememberMe,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await userManager.FindByNameAsync(userName);
        if (user is null)
        {
            return new IdentityLoginOutcome(IdentityLoginStatus.InvalidCredentials);
        }

        if (user.Status != UserAccountStatus.Active)
        {
            return new IdentityLoginOutcome(IdentityLoginStatus.Inactive);
        }

        if (!user.EmailConfirmed)
        {
            return new IdentityLoginOutcome(IdentityLoginStatus.EmailConfirmationRequired);
        }

        var result = await signInManager.PasswordSignInAsync(
            user,
            password,
            rememberMe,
            lockoutOnFailure: true);

        if (result.Succeeded)
        {
            return new IdentityLoginOutcome(
                IdentityLoginStatus.Succeeded,
                await IdentityProfileMapper.ToProfileAsync(user, userManager));
        }

        if (result.IsLockedOut)
        {
            return new IdentityLoginOutcome(IdentityLoginStatus.LockedOut);
        }

        if (result.IsNotAllowed)
        {
            return new IdentityLoginOutcome(IdentityLoginStatus.EmailConfirmationRequired);
        }

        return new IdentityLoginOutcome(IdentityLoginStatus.InvalidCredentials);
    }

    public async Task SignOutAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await signInManager.SignOutAsync();
    }

    public async Task<Result> RefreshCurrentSignInAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var principal = httpContextAccessor.HttpContext?.User;
        var user = principal is null ? null : await userManager.GetUserAsync(principal);
        if (user is null)
        {
            return Result.Failure(new Error(
                "Authentication.Required",
                "The authenticated user could not be found.",
                ErrorCategory.Unauthorized));
        }

        await signInManager.RefreshSignInAsync(user);
        return Result.Success();
    }

    public async Task<IdentityUserProfile?> GetCurrentUserAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var principal = httpContextAccessor.HttpContext?.User;
        if (principal is null)
        {
            return null;
        }

        var user = await userManager.GetUserAsync(principal);
        return user is null ||
            user.Status != UserAccountStatus.Active ||
            !user.EmailConfirmed
                ? null
                : await IdentityProfileMapper.ToProfileAsync(user, userManager);
    }
}
