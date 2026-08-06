using Restoranko.Infrastructure.Domains.Cloudinary;

namespace Restoranko.Infrastructure.Configuration;

public static class InfrastructureDomainServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureDomains(this IServiceCollection services)
    {
        services.AddScoped<IStorageService, CloudinaryService>();

        return services;
    }
}
