using GCTL.Core.Results;

namespace GCTL.Core.Identity;

public interface IEmailConfirmationTokenStore
{
    Task<Result<string>> GenerateTokenAsync(
        string userId,
        CancellationToken cancellationToken);

    Task<Result> ConfirmEmailAsync(
        string userId,
        string token,
        CancellationToken cancellationToken);
}
