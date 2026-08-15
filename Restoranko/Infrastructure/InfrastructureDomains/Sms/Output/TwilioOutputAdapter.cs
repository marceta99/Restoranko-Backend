using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Restoranko.Infrastructure.Settings;
using Restoranko.Shared;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

namespace Restoranko.Infrastructure.InfrastructureDomains.Sms.Output;

public sealed class TwilioOutputAdapter(
    IOptions<TwilioSettings> settings,
    ILogger<TwilioOutputAdapter> logger) : ITwilioOutputAdapter
{
    private readonly TwilioSettings _settings = settings.Value;

    public async Task<Result> SendAsync(string toPhoneNumber, string body)
    {
        try
        {
            TwilioClient.Init(_settings.ApiKeySid, _settings.ApiKeySecret, _settings.AccountSid);

            await MessageResource.CreateAsync(
                body: body,
                from: new PhoneNumber(_settings.FromPhoneNumber),
                to: new PhoneNumber(toPhoneNumber));

            return Result.Success();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send SMS to {ToPhoneNumber}", toPhoneNumber);
            return Error.Unexpected("Sms.SendFailed", "Failed to send SMS.");
        }
    }
}
