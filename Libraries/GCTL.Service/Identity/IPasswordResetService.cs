using GCTL.Core.Results;

namespace GCTL.Service.Identity;

public interface IPasswordResetService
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
