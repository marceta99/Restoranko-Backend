using Restoranko.Infrastructure.InfrastructureDomains.Cloudinary;

namespace Restoranko.Infrastructure.DIExtensions;

public static class InfrastructureDomainServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureDomains(this IServiceCollection services)
    {
        services.AddScoped<IStorageService, CloudinaryService>();

        return services;
    }
}
