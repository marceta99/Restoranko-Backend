namespace Restoranko.Infrastructure.Configuration;

public sealed class EmailSettings
{
    public required string SmtpHost { get; init; }
    public int SmtpPort { get; init; } = 587;
    public required string FromEmail { get; init; }
    public required string Username { get; init; }
    public required string Password { get; init; }
}
