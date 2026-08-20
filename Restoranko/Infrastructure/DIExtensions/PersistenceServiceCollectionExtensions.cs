using Microsoft.EntityFrameworkCore;
using Restoranko.Domains.Managers.Adapters.Output;
using Restoranko.Domains.Managers.Ports.Output;
using Restoranko.Domains.Messaging.Adapters.Output;
using Restoranko.Domains.Messaging.Ports.Output;
using Restoranko.Domains.Ordering.Adapters.Output;
using Restoranko.Domains.Ordering.Ports.Output;
using Restoranko.Domains.SupplierProducts.Adapters.Output;
using Restoranko.Domains.SupplierProducts.Ports.Output;
using Restoranko.Infrastructure.Persistence;
using Restoranko.Shared;

namespace Restoranko.Infrastructure.DIExtensions;

public static class PersistenceServiceCollectionExtensions
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("RestorankoDatabase")
            ?? throw new InvalidOperationException("Connection string 'RestorankoDatabase' is not configured.");

        services.AddDbContext<RestorankoDbContext>(options =>
            options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 0))));

        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<ISupplierProductRepository, SupplierProductRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IPriceReminderMessageRepository, PriceReminderMessageRepository>();
        services.AddScoped<IRestaurantManagerAssignmentRepository, RestaurantManagerAssignmentRepository>();

        return services;
    }
}
