namespace Restoranko.Infrastructure.Configuration;

public sealed class TokenSettings
{
    public required string Secret { get; init; }
    public required string Issuer { get; init; }
    public required string Audience { get; init; }
    public double AccessTokenExpiryMinutes { get; init; } = 60;
}
