using Restoranko.Domains.User.Domain.Models;

namespace Restoranko.Infrastructure.DIExtensions;

public static class AuthorizationServiceCollectionExtensions
{
    public static IServiceCollection AddRoleAuthorizationPolicies(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy(nameof(Role.SuperAdmin), policy =>
                policy.RequireRole(nameof(Role.SuperAdmin)));

            options.AddPolicy(nameof(Role.RestaurantChainAdmin), policy =>
                policy.RequireRole(nameof(Role.RestaurantChainAdmin)));

            options.AddPolicy(nameof(Role.RestaurantManager), policy =>
                policy.RequireRole(nameof(Role.RestaurantManager)));

            options.AddPolicy("RestaurantUser", policy =>
                policy.RequireRole(nameof(Role.RestaurantChainAdmin), nameof(Role.RestaurantManager)));
        });

        return services;
    }
}
