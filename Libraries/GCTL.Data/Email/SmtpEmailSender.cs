using System.IO;
using System.Net.Sockets;
using GCTL.Core.Email;
using GCTL.Core.Errors;
using GCTL.Core.Results;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace GCTL.Data.Email;

internal sealed class SmtpEmailSender(
    IOptions<EmailSmtpOptions> options,
    ILogger<SmtpEmailSender> logger) : IEmailSender
{
    public async Task<Result> SendAsync(
        EmailMessage email,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var settings = options.Value;
        if (!IsConfigured(settings))
        {
            return DeliveryFailure(
                "Email.ConfigurationInvalid",
                "Email delivery is not configured correctly.");
        }

        MailboxAddress recipient;
        try
        {
            recipient = MailboxAddress.Parse(email.ToAddress);
        }
        catch (ParseException)
        {
            return Result.Failure(new Error(
                "Email.InvalidRecipient",
                "The email recipient address is invalid.",
                ErrorCategory.Validation));
        }

        try
        {
            using var client = new SmtpClient
            {
                Timeout = checked(settings.TimeoutSeconds * 1000)
            };
            var security = settings.UseSslOnConnect
                ? SecureSocketOptions.SslOnConnect
                : SecureSocketOptions.StartTls;

            await client.ConnectAsync(settings.Host, settings.Port, security, cancellationToken);
            await client.AuthenticateAsync(settings.UserName, settings.Password, cancellationToken);

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(settings.FromDisplayName, settings.FromAddress));
            message.To.Add(recipient);
            message.Subject = email.Subject;
            message.Body = new BodyBuilder
            {
                TextBody = email.TextBody,
                HtmlBody = email.HtmlBody
            }.ToMessageBody();

            await client.SendAsync(message, cancellationToken);
            await client.DisconnectAsync(true, cancellationToken);
            return Result.Success();
        }
        catch (Exception exception) when (
            exception is ProtocolException or
                CommandException or
                ServiceNotConnectedException or
                ServiceNotAuthenticatedException or
                SocketException or
                IOException or
                System.Security.Authentication.AuthenticationException or
                MailKit.Security.AuthenticationException or
                TimeoutException)
        {
            logger.LogError(exception, "SMTP email delivery failed for configured host {SmtpHost}.", settings.Host);
            return DeliveryFailure("Email.DeliveryFailed", "Email could not be delivered.");
        }
    }

    private static bool IsConfigured(EmailSmtpOptions settings) =>
        !string.IsNullOrWhiteSpace(settings.Host) &&
        Uri.CheckHostName(settings.Host) != UriHostNameType.Unknown &&
        settings.Port is > 0 and <= 65535 &&
        !string.IsNullOrWhiteSpace(settings.UserName) &&
        !string.IsNullOrWhiteSpace(settings.Password) &&
        IsValidMailbox(settings.FromAddress) &&
        !string.IsNullOrWhiteSpace(settings.FromDisplayName) &&
        settings.TimeoutSeconds is > 0 and <= 120;

    private static bool IsValidMailbox(string address)
    {
        if (string.IsNullOrWhiteSpace(address))
        {
            return false;
        }

        try
        {
            return MailboxAddress.Parse(address).Address.Equals(address, StringComparison.OrdinalIgnoreCase);
        }
        catch (ParseException)
        {
            return false;
        }
    }

    private static Result DeliveryFailure(string code, string message) =>
        Result.Failure(new Error(code, message, ErrorCategory.Failure));
}
