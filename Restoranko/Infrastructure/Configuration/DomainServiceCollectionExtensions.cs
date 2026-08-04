using Restoranko.Domains.Auth.Adapters.Output;
using Restoranko.Domains.Auth.Ports.Output;

namespace Restoranko.Infrastructure.Configuration;

public static class DomainServiceCollectionExtensions
{
    public static IServiceCollection AddDomainServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<TokenSettings>(configuration.GetSection("Jwt"));

        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}
