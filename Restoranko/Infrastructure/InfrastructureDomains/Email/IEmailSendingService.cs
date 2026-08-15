using Restoranko.Shared;

namespace Restoranko.Infrastructure.InfrastructureDomains.Email;

public interface IEmailSendingService
{
    Task<Result> SendAsync(string toEmail, string fromName, string subject, string htmlBody);
}
