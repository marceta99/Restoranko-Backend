using Restoranko.Domains.Auth.Adapters.Output;
using Restoranko.Domains.Auth.Ports.Output;
using Restoranko.Infrastructure.InfrastructureDomains.BackgroundJobs.Output;
using Restoranko.Infrastructure.InfrastructureDomains.Sms.Output;

namespace Restoranko.Infrastructure.DIExtensions;

public static class OutputAdapterServiceCollectionExtensions
{
    public static IServiceCollection AddOutputAdapters(this IServiceCollection services)
    {
        services.AddScoped<ITokenGenerationOutputAdapter, TokenGenerationOutputAdapter>();
        services.AddScoped<ITwilioOutputAdapter, TwilioOutputAdapter>();
        services.AddScoped<IRecurringJobOutputAdapter, HangfireRecurringJobOutputAdapter>();

        return services;
    }
}
