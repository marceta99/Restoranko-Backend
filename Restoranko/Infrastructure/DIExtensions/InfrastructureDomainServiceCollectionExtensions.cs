using Restoranko.Infrastructure.InfrastructureDomains.Cloudinary;
using Restoranko.Infrastructure.InfrastructureDomains.Email;

namespace Restoranko.Infrastructure.DIExtensions;

public static class InfrastructureDomainServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureDomains(this IServiceCollection services)
    {
        services.AddScoped<IStorageService, CloudinaryService>();
        services.AddScoped<IEmailSendingService, EmailSendingService>();

        return services;
    }
}
