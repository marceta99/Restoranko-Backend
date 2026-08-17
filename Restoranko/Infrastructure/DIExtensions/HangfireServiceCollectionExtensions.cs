using Hangfire;
using Hangfire.MySql;
using Restoranko.Infrastructure.InfrastructureDomains.BackgroundJobs;

namespace Restoranko.Infrastructure.DIExtensions;

public static class HangfireServiceCollectionExtensions
{
    public static IServiceCollection AddHangfireJobs(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("RestorankoDatabase")
            ?? throw new InvalidOperationException("Connection string 'RestorankoDatabase' is not configured.");

        services.AddHangfire(config => config
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UseStorage(new MySqlStorage(connectionString, new MySqlStorageOptions
            {
                TablesPrefix = "Hangfire_",
                PrepareSchemaIfNecessary = true,
                QueuePollInterval = TimeSpan.FromMinutes(15),
            })));

        services.AddHangfireServer();
        services.AddScoped<PriceReminderJob>();

        return services;
    }
}
