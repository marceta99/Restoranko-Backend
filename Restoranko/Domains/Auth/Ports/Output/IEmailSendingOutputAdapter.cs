using Restoranko.Shared;

namespace Restoranko.Domains.Auth.Ports.Output;

public interface IEmailSendingOutputAdapter
{
    Task<Result> SendAsync(string toEmail, string fromName, string subject, string htmlBody);
}
