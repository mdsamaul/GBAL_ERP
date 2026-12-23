using GCTL.Core.Errors;
using GCTL.Core.Identity;
using GCTL.Core.Results;
using Microsoft.AspNetCore.Identity;

namespace GCTL.Data.Identity;

internal sealed class IdentityPasswordResetTokenStore(UserManager<GCTLUser> userManager)
    : IPasswordResetTokenStore
{
    public async Task<Result<string>> GenerateTokenAsync(
        string userId,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await userManager.FindByIdAsync(userId);
        if (user is null || user.Status != UserAccountStatus.Active || !user.EmailConfirmed)
        {
            return Result<string>.Failure(new Error(
                "User.PasswordResetUnavailable",
                "The account is unavailable for password reset.",
                ErrorCategory.Validation));
        }

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        return Result<string>.Success(token);
    }

    public async Task<Result> ResetPasswordAsync(
        string userId,
        string token,
        string newPassword,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (string.IsNullOrWhiteSpace(token) || string.IsNullOrWhiteSpace(newPassword))
        {
            return InvalidResetRequest();
        }

        var user = await userManager.FindByIdAsync(userId);
        if (user is null || user.Status != UserAccountStatus.Active || !user.EmailConfirmed)
        {
            return InvalidResetRequest();
        }

        var result = await userManager.ResetPasswordAsync(user, token, newPassword);
        return result.Succeeded ? Result.Success() : InvalidResetRequest();
    }

    private static Result InvalidResetRequest() =>
        Result.Failure(new Error(
            "User.InvalidPasswordReset",
            "The reset link is invalid or expired, or the new password does not meet the security requirements.",
            ErrorCategory.Validation));
}
