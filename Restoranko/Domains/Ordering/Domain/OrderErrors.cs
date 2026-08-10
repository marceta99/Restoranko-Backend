using Restoranko.Shared;

namespace Restoranko.Domains.Ordering.Domain;

public static class OrderErrors
{
    public static Error RestaurantUserNotFound => Error.Unauthorized(
        OrderErrorCodes.RestaurantUserNotFound,
        "Restaurant user not found for the current caller.");
}
