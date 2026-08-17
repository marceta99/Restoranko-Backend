using Hangfire;
using Hangfire.MySql;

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
            })));

        services.AddHangfireServer();

        return services;
    }
}
