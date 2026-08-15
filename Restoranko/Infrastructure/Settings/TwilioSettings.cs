namespace Restoranko.Infrastructure.Settings;

public sealed class TwilioSettings
{
    public required string AccountSid { get; init; }
    public required string ApiKeySid { get; init; }
    public required string ApiKeySecret { get; init; }
    public required string FromPhoneNumber { get; init; }
}
