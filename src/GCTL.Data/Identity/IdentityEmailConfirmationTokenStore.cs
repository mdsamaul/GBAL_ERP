using GCTL.Core.Errors;
using GCTL.Core.Identity;
using GCTL.Core.Results;
using Microsoft.AspNetCore.Identity;

namespace GCTL.Data.Identity;

internal sealed class IdentityEmailConfirmationTokenStore(UserManager<GCTLUser> userManager)
    : IEmailConfirmationTokenStore
{
    public async Task<Result<string>> GenerateTokenAsync(
        string userId,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return Result<string>.Failure(new Error(
                "User.NotFound",
                "The user was not found.",
                ErrorCategory.NotFound));
        }

        if (user.EmailConfirmed)
        {
            return Result<string>.Failure(new Error(
                "User.EmailAlreadyConfirmed",
                "The email address has already been confirmed.",
                ErrorCategory.Conflict));
        }

        var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
        return Result<string>.Success(token);
    }

    public async Task<Result> ConfirmEmailAsync(
        string userId,
        string token,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (string.IsNullOrWhiteSpace(token))
        {
            return Result.Failure(new Error(
                "User.InvalidConfirmationToken",
                "The confirmation token is invalid.",
                ErrorCategory.Validation));
        }

        var user = await userManager.FindByIdAsync(userId);
        if (user is null)
        {
            return Result.Failure(new Error(
                "User.NotFound",
                "The user was not found.",
                ErrorCategory.NotFound));
        }

        var result = await userManager.ConfirmEmailAsync(user, token);
        return result.Succeeded
            ? Result.Success()
            : Result.Failure(new Error(
                "User.InvalidConfirmationToken",
                "The confirmation token is invalid or expired.",
                ErrorCategory.Validation));
    }
}
