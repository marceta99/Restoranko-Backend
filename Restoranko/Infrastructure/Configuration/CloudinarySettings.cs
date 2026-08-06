namespace Restoranko.Infrastructure.Configuration;

public sealed class CloudinarySettings
{
    public required string CloudName { get; init; }
    public required string ApiKey { get; init; }
    public required string ApiSecret { get; init; }
}
