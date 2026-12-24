using GCTL.Core.Identity;
using GCTL.Core.Results;

namespace GCTL.Service.Identity;

internal sealed class PasswordResetService(IPasswordResetTokenStore store)
    : IPasswordResetService
{
    public Task<Result<string>> GenerateTokenAsync(
        string userId,
        CancellationToken cancellationToken) =>
        store.GenerateTokenAsync(userId, cancellationToken);

    public Task<Result> ResetPasswordAsync(
        string userId,
        string token,
        string newPassword,
        CancellationToken cancellationToken) =>
        store.ResetPasswordAsync(userId, token, newPassword, cancellationToken);
}
