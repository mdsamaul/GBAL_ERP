using GCTL.Core.Identity;
using GCTL.Core.Results;

namespace GCTL.Service.Identity;

internal sealed class EmailConfirmationService(IEmailConfirmationTokenStore store)
    : IEmailConfirmationService
{
    public Task<Result<string>> GenerateTokenAsync(
        string userId,
        CancellationToken cancellationToken) =>
        store.GenerateTokenAsync(userId, cancellationToken);

    public Task<Result> ConfirmEmailAsync(
        string userId,
        string token,
        CancellationToken cancellationToken) =>
        store.ConfirmEmailAsync(userId, token, cancellationToken);
}
