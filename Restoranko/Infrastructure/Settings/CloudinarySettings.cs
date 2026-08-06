namespace Restoranko.Infrastructure.Settings;

public sealed class CloudinarySettings
{
    public required string CloudName { get; init; }
    public required string ApiKey { get; init; }
    public required string ApiSecret { get; init; }
    public required string Environment { get; init; }
}
