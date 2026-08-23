namespace Restoranko.Domains.Ordering.Domain.Models;

public enum DeliveryStatus
{
    InsideCart,
    OrderMessageSentToSupplier,
    OrderMessageSentToSupplierFailed,
    RestaurantReceivedOrder,
    RestaurantPartiallyReceivedOrder,
    RestaurantDidNotReceiveOrder
}
