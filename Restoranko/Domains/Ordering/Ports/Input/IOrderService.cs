using Restoranko.Domains.Ordering.Domain.DomainModelDtos;
using Restoranko.Domains.Ordering.Domain.Models;
using Restoranko.Shared;

namespace Restoranko.Domains.Ordering.Ports.Input;

public interface IOrderService
{
    Task<Result<IReadOnlyList<OrderableOfferModelDto>>> SearchOffers(Guid userId, Guid restaurantId, string? productName);

    Task<Result<CartModelDto>> GetOrderCart(Guid userId, Guid restaurantId);

    Task<Result<CartModelDto>> AddItemToOrderCart(Guid userId, Guid restaurantId, CartOrderItemModelDto cartItem);

    Task<Result<CartModelDto>> UpdateOrderCartItemQuantity(Guid userId, Guid restaurantId, Guid cartItemId, decimal quantity);

    Task<Result<CartModelDto>> RemoveOrderCartItem(Guid userId, Guid restaurantId, Guid cartItemId);

    Task<Result<CartModelDto>> SetNoteToSupplier(Guid userId, Guid restaurantId, Guid supplierId, string? note);

    Task<Result<PlacedOrderModelDto>> PlaceOrder(Guid userId, Guid restaurantId);

    Task<Result<IReadOnlyList<PlacedOrderModelDto>>> GetOrderHistory(Guid userId, Guid restaurantId, OrderHistoryFilterModelDto filter);

    Task<Result<ChainOrderHistoryModelDto>> GetChainOrderHistory(Guid userId, ChainOrderHistoryFilterModelDto filter);

    Task<Result<PlacedOrderModelDto>> MarkSupplierOrderDeliveryStatus(
        Guid userId, Guid restaurantId, Guid orderId, Guid supplierId, DeliveryOutcome outcome, string? deliveryNote);
}
