using Restoranko.Domains.Ordering.Domain.Models;
using Restoranko.Infrastructure.Persistence;

namespace Restoranko.Domains.Ordering.Ports.Output;

public interface IOrderRepository : IRepository<Order>
{
    Task<Order?> GetDraftOrderForRestaurant(Guid restaurantId);
}
