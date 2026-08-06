using Restoranko.Shared;

namespace Restoranko.Domains.Restaurants.Domain;

public static class RestaurantErrors
{
    public static Error CallerHasNoChain => Error.Unauthorized(
        RestaurantErrorCodes.CallerHasNoChain,
        "The current user is not associated with a restaurant chain.");
}
