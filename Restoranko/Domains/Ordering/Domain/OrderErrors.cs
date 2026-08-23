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

    public static Error CartSupplierGroupNotFound => Error.NotFound(
        OrderErrorCodes.CartSupplierGroupNotFound,
        "You have no items from this supplier in your cart.");

    public static Error CartIsEmpty => Error.Conflict(
        OrderErrorCodes.CartIsEmpty,
        "Your cart is empty.");

    public static Error OrderNotDraft => Error.Conflict(
        OrderErrorCodes.OrderNotDraft,
        "This order has already been placed.");

    public static Error OrderNotFound => Error.NotFound(
        OrderErrorCodes.OrderNotFound,
        "Order not found.");

    public static Error SupplierNotInOrder => Error.NotFound(
        OrderErrorCodes.SupplierNotInOrder,
        "This order has no items from this supplier.");

    public static Error DeliveryNoteRequiredForPartialReceipt => Error.Validation(
        OrderErrorCodes.DeliveryNoteRequiredForPartialReceipt,
        "A delivery note is required when marking an order as partially received.");

    public static Error DeliveryNoteRequiredForNotDelivered => Error.Validation(
        OrderErrorCodes.DeliveryNoteRequiredForNotDelivered,
        "A delivery note is required when marking an order as not delivered.");

    // Takes the company name: the caller has to know which supplier closed, since the cart may
    // span several and only one of them blocks placing.
    public static Error SupplierNoLongerAcceptingOrders(string supplierCompanyName) => Error.Conflict(
        OrderErrorCodes.SupplierNotAcceptingOrders,
        $"{supplierCompanyName} is no longer accepting orders right now.");
}
