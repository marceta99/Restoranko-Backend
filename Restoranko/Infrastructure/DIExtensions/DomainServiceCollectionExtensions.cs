using Restoranko.Domains.Auth.Adapters.Output;
using Restoranko.Domains.Auth.Domain.Services;
using Restoranko.Domains.Auth.Ports.Input;
using Restoranko.Domains.Auth.Ports.Output;
using Restoranko.Domains.Chains.Domain.Services;
using Restoranko.Domains.Chains.Ports.Input;
using Restoranko.Domains.Managers.Domain.Services;
using Restoranko.Domains.Managers.Ports.Input;
using Restoranko.Domains.Ordering.Domain.Services;
using Restoranko.Domains.Ordering.Ports.Input;
using Restoranko.Domains.Pricing.Domain.Services;
using Restoranko.Domains.Pricing.Ports.Input;
using Restoranko.Domains.Products.Domain.Services;
using Restoranko.Domains.Products.Ports.Input;
using Restoranko.Domains.Restaurants.Domain.Services;
using Restoranko.Domains.Restaurants.Ports.Input;
using Restoranko.Domains.SupplierProducts.Domain.Services;
using Restoranko.Domains.SupplierProducts.Ports.Input;
using Restoranko.Domains.Suppliers.Domain.Services;
using Restoranko.Domains.Suppliers.Ports.Input;
using Restoranko.Domains.User.Domain.Services;
using Restoranko.Domains.User.Ports.Input;

namespace Restoranko.Infrastructure.DIExtensions;

public static class DomainServiceCollectionExtensions
{
    public static IServiceCollection AddDomainServices(this IServiceCollection services)
    {
        services.AddScoped<ITokenGenerationOutputAdapter, TokenGenerationOutputAdapter>();
        services.AddScoped<IEmailSendingOutputAdapter, EmailSendingOutputAdapter>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IChainService, ChainService>();
        services.AddScoped<IRestaurantService, RestaurantService>();
        services.AddScoped<IManagerService, ManagerService>();
        services.AddScoped<ISupplierService, SupplierService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<ISupplierProductService, SupplierProductService>();
        services.AddScoped<IPriceService, PriceService>();
        services.AddScoped<IOrderService, OrderService>();

        return services;
    }
}
