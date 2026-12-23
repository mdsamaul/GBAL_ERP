using GCTL.Core.Results;

namespace GCTL.Core.Email;

public interface IEmailSender
{
    Task<Result> SendAsync(EmailMessage message, CancellationToken cancellationToken);
}
