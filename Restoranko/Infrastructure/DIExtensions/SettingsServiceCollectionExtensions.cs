using Restoranko.Infrastructure.Settings;

namespace Restoranko.Infrastructure.DIExtensions;

public static class SettingsServiceCollectionExtensions
{
    public static IServiceCollection AddSettings(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<TokenSettings>(configuration.GetSection("Jwt"));
        services.Configure<EmailSettings>(configuration.GetSection("Email"));
        services.Configure<ClientSettings>(configuration.GetSection("Client"));
        services.Configure<CloudinarySettings>(configuration.GetSection("Cloudinary"));
        services.Configure<TwilioSettings>(configuration.GetSection("Twilio"));
        services.Configure<HangfireSettings>(configuration.GetSection("Hangfire"));

        return services;
    }
}
