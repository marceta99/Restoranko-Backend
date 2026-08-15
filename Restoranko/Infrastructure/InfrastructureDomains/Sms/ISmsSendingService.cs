using Restoranko.Shared;

namespace Restoranko.Infrastructure.InfrastructureDomains.Sms;

public interface ISmsSendingService
{
    Task<Result> SendAsync(string toPhoneNumber, string body);
}
