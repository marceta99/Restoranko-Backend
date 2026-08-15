using Restoranko.Infrastructure.InfrastructureDomains.Sms.Output;
using Restoranko.Shared;

namespace Restoranko.Infrastructure.InfrastructureDomains.Sms;

public sealed class SmsSendingService(ITwilioOutputAdapter twilioOutputAdapter) : ISmsSendingService
{
    public Task<Result> SendAsync(string toPhoneNumber, string body) =>
        twilioOutputAdapter.SendAsync(toPhoneNumber, body);
}
