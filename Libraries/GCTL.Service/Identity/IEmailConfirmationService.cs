using GCTL.Core.Results;

namespace GCTL.Service.Identity;

public interface IEmailConfirmationService
{
    Task<Result<string>> GenerateTokenAsync(
        string userId,
        CancellationToken cancellationToken);

    Task<Result> ConfirmEmailAsync(
        string userId,
        string token,
        CancellationToken cancellationToken);
}
