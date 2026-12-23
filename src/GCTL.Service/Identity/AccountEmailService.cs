using System.Text.Encodings.Web;
using GCTL.Core.Email;
using GCTL.Core.Errors;
using GCTL.Core.Identity;
using GCTL.Core.Results;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace GCTL.Service.Identity;

internal sealed class AccountEmailService(
    IUserManagementService userManagementService,
    IEmailConfirmationService emailConfirmationService,
    IPasswordResetService passwordResetService,
    IEmailSender emailSender,
    IOptions<AccountEmailOptions> options,
    ILogger<AccountEmailService> logger) : IAccountEmailService
{
    public async Task<Result> SendConfirmationEmailAsync(
        string userId,
        CancellationToken cancellationToken)
    {
        var user = await userManagementService.GetUserAsync(userId, cancellationToken);
        if (user is null)
        {
            return Failure("User.NotFound", "The user was not found.", ErrorCategory.NotFound);
        }

        if (user.EmailConfirmed)
        {
            return Failure(
                "User.EmailAlreadyConfirmed",
                "The email address has already been confirmed.",
                ErrorCategory.Conflict);
        }

        var token = await emailConfirmationService.GenerateTokenAsync(userId, cancellationToken);
        if (token.IsFailure)
        {
            return Result.Failure(token.Error ??
                throw new InvalidOperationException("Failed confirmation token generation returned no error."));
        }

        var link = BuildLink("Account/ConfirmEmail", user.Id, token.Value!);
        if (link.IsFailure)
        {
            return Result.Failure(link.Error ??
                throw new InvalidOperationException("Failed confirmation link creation returned no error."));
        }

        return await SendAsync(
            user.Email,
            "Confirm your GCTL ERP email address",
            $"Confirm your email address using this link: {link.Value}",
            $"<p>Confirm your GCTL ERP email address:</p><p><a href=\"{HtmlEncoder.Default.Encode(link.Value!)}\">Confirm email</a></p>",
            cancellationToken);
    }

    public async Task<Result> RequestEmailConfirmationAsync(
        string email,
        CancellationToken cancellationToken)
    {
        var user = await userManagementService.GetUserByEmailAsync(email, cancellationToken);
        if (user is null || user.EmailConfirmed)
        {
            return Result.Success();
        }

        return await SendConfirmationEmailAsync(user.Id, cancellationToken);
    }

    public Task<Result> ConfirmEmailAsync(
        string userId,
        string token,
        CancellationToken cancellationToken) =>
        emailConfirmationService.ConfirmEmailAsync(userId, token, cancellationToken);

    public async Task<Result> RequestPasswordResetAsync(
        string email,
        CancellationToken cancellationToken)
    {
        var user = await userManagementService.GetUserByEmailAsync(email, cancellationToken);
        if (user is null ||
            user.Status != UserAccountStatus.Active ||
            !user.EmailConfirmed)
        {
            return Result.Success();
        }

        var token = await passwordResetService.GenerateTokenAsync(user.Id, cancellationToken);
        if (token.IsFailure)
        {
            logger.LogWarning(
                "Password reset token generation was rejected with code {ErrorCode}.",
                token.Error?.Code);
            return Result.Success();
        }

        var link = BuildLink("Account/ResetPassword", user.Id, token.Value!);
        if (link.IsFailure)
        {
            LogFailure(link.Error);
            return Result.Failure(link.Error ??
                throw new InvalidOperationException("Failed reset link creation returned no error."));
        }

        return await SendAsync(
            user.Email,
            "Reset your GCTL ERP password",
            $"Reset your password using this link: {link.Value}",
            $"<p>A password reset was requested for your GCTL ERP account.</p><p><a href=\"{HtmlEncoder.Default.Encode(link.Value!)}\">Reset password</a></p><p>If you did not request this, you can ignore this message.</p>",
            cancellationToken);
    }

    public Task<Result> ResetPasswordAsync(
        string userId,
        string token,
        string newPassword,
        CancellationToken cancellationToken) =>
        passwordResetService.ResetPasswordAsync(userId, token, newPassword, cancellationToken);

    private async Task<Result> SendAsync(
        string recipient,
        string subject,
        string textBody,
        string htmlBody,
        CancellationToken cancellationToken)
    {
        var result = await emailSender.SendAsync(
            new EmailMessage(recipient, subject, textBody, htmlBody),
            cancellationToken);
        if (result.IsFailure)
        {
            LogFailure(result.Error);
        }

        return result;
    }

    private Result<string> BuildLink(string path, string userId, string token)
    {
        if (!Uri.TryCreate(options.Value.PublicBaseUrl, UriKind.Absolute, out var baseUri) ||
            baseUri.Scheme != Uri.UriSchemeHttps ||
            !string.IsNullOrEmpty(baseUri.UserInfo) ||
            !string.IsNullOrEmpty(baseUri.Query) ||
            !string.IsNullOrEmpty(baseUri.Fragment)
        )
        {
            return Result<string>.Failure(new Error(
                "Email.PublicBaseUrlInvalid",
                "The secure public application URL is not configured.",
                ErrorCategory.Failure));
        }

        var root = new Uri(baseUri.AbsoluteUri.TrimEnd('/') + "/", UriKind.Absolute);
        var link = new Uri(root, path);
        var builder = new UriBuilder(link)
        {
            Query = $"userId={Uri.EscapeDataString(userId)}&token={Uri.EscapeDataString(token)}"
        };
        return Result<string>.Success(builder.Uri.AbsoluteUri);
    }

    private void LogFailure(Error? error)
    {
        logger.LogError(
            "Account email workflow failed with code {ErrorCode}.",
            error?.Code ?? "Email.Unknown");
    }

    private static Result Failure(string code, string message, ErrorCategory category) =>
        Result.Failure(new Error(code, message, category));
}
