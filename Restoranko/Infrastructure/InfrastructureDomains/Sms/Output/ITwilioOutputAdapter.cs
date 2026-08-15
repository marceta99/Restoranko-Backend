using Restoranko.Shared;

namespace Restoranko.Infrastructure.InfrastructureDomains.Sms.Output;

public interface ITwilioOutputAdapter
{
    Task<Result> SendAsync(string toPhoneNumber, string body);
}
