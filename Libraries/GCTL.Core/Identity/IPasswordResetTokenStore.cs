using GCTL.Core.Results;

namespace GCTL.Core.Identity;

public interface IPasswordResetTokenStore
{
    Task<Result<string>> GenerateTokenAsync(
        string userId,
        CancellationToken cancellationToken);

    Task<Result> ResetPasswordAsync(
        string userId,
        string token,
        string newPassword,
        CancellationToken cancellationToken);
}
