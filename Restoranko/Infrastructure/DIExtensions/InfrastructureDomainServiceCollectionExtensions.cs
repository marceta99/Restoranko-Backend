using Restoranko.Infrastructure.InfrastructureDomains.Cloudinary;
using Restoranko.Infrastructure.InfrastructureDomains.Email;
using Restoranko.Infrastructure.InfrastructureDomains.Sms;

namespace Restoranko.Infrastructure.DIExtensions;

public static class InfrastructureDomainServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureDomains(this IServiceCollection services)
    {
        services.AddScoped<IStorageService, CloudinaryService>();
        services.AddScoped<IEmailSendingService, EmailSendingService>();
        services.AddScoped<ISmsSendingService, SmsSendingService>();

        return services;
    }
}
