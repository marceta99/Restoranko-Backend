using Restoranko.Domains.Auth.Adapters.Output;
using Restoranko.Domains.Auth.Domain.Services;
using Restoranko.Domains.Auth.Ports.Input;
using Restoranko.Domains.Auth.Ports.Output;

namespace Restoranko.Infrastructure.Configuration;

public static class DomainServiceCollectionExtensions
{
    public static IServiceCollection AddDomainServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<TokenSettings>(configuration.GetSection("Jwt"));
        services.Configure<EmailSettings>(configuration.GetSection("Email"));

        services.AddScoped<ITokenGenerationOutputAdapter, TokenGenerationOutputAdapter>();
        services.AddScoped<IEmailSendingOutputAdapter, EmailSendingOutputAdapter>();
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}
