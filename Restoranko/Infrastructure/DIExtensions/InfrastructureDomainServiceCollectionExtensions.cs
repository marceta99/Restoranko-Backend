using Restoranko.Infrastructure.InfrastructureDomains.Cloudinary;
using Restoranko.Infrastructure.InfrastructureDomains.Email;
using Restoranko.Infrastructure.InfrastructureDomains.Sms;
using Restoranko.Infrastructure.InfrastructureDomains.Sms.Output;

namespace Restoranko.Infrastructure.DIExtensions;

public static class InfrastructureDomainServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructureDomains(this IServiceCollection services)
    {
        services.AddScoped<IStorageService, CloudinaryService>();
        services.AddScoped<IEmailSendingService, EmailSendingService>();
        services.AddScoped<ISmsSendingService, SmsSendingService>();
        services.AddScoped<ITwilioOutputAdapter, TwilioOutputAdapter>();

        return services;
    }
}
