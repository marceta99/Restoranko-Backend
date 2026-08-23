using Restoranko.Domains.Ordering.Domain.Models;
using Restoranko.Infrastructure.Persistence;

namespace Restoranko.Domains.Ordering.Ports.Output;

public interface IOrderRepository : IRepository<Order>
{
    Task<Order?> GetDraftOrderForUser(Guid userId, Guid restaurantId);

    Task<Order?> GetPlacedOrderForRestaurant(Guid orderId, Guid restaurantId);

    Task<IList<Order>> GetOrderHistory(
        Guid restaurantId, DateOnly? fromDate, DateOnly? toDate, Guid? supplierId, DeliveryStatus? status);

    Task<IList<Order>> GetChainOrderHistory(IReadOnlyCollection<Guid> restaurantIds, DateOnly? fromDate, DateOnly? toDate);
}
