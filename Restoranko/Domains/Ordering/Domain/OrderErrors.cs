using Restoranko.Shared;

namespace Restoranko.Domains.Ordering.Domain;

public static class OrderErrors
{
    public static Error RestaurantUserNotFound => Error.Unauthorized(
        OrderErrorCodes.RestaurantUserNotFound,
        "Restaurant user not found for the current caller.");

    public static Error RestaurantNotFound => Error.NotFound(
        OrderErrorCodes.RestaurantNotFound,
        "Restaurant not found.");

    public static Error RestaurantAccessDenied => Error.Forbidden(
        OrderErrorCodes.RestaurantAccessDenied,
        "You are not assigned to this restaurant.");

    public static Error SupplierProductNotOrderable => Error.NotFound(
        OrderErrorCodes.SupplierProductNotOrderable,
        "This product is not linked to this supplier, or has no price set.");

    public static Error SupplierNotAcceptingOrders => Error.Conflict(
        OrderErrorCodes.SupplierNotAcceptingOrders,
        "This supplier is not accepting orders right now.");

    public static Error NoRepresentativeAssigned => Error.Conflict(
        OrderErrorCodes.NoRepresentativeAssigned,
        "No sales representative is assigned to this restaurant for this supplier.");

    public static Error CartItemNotFound => Error.NotFound(
        OrderErrorCodes.CartItemNotFound,
        "This item is not in your cart.");
}
