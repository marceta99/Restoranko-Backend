using Restoranko.Shared;

namespace Restoranko.Domains.Restaurants.Domain;

public static class RestaurantErrors
{
    public static Error RestaurantUserNotFound => Error.Unauthorized(
        RestaurantErrorCodes.RestaurantUserNotFound,
        "Restaurant user not found for the current caller.");

    public static Error RestaurantNotFound => Error.NotFound(
        RestaurantErrorCodes.RestaurantNotFound,
        "Restaurant not found.");
}
