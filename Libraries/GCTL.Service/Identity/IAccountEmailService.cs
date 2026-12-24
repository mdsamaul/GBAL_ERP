using GCTL.Core.Results;

namespace GCTL.Service.Identity;

public interface IAccountEmailService
{
    Task<Result> SendConfirmationEmailAsync(
        string userId,
        CancellationToken cancellationToken);

    Task<Result> RequestEmailConfirmationAsync(
        string email,
        CancellationToken cancellationToken);

    Task<Result> ConfirmEmailAsync(
        string userId,
        string token,
        CancellationToken cancellationToken);

    Task<Result> RequestPasswordResetAsync(
        string email,
        CancellationToken cancellationToken);

    Task<Result> ResetPasswordAsync(
        string userId,
        string token,
        string newPassword,
        CancellationToken cancellationToken);
}
