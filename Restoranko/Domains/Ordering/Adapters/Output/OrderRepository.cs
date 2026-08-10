using Microsoft.EntityFrameworkCore;
using Restoranko.Domains.Ordering.Domain.Models;
using Restoranko.Domains.Ordering.Ports.Output;
using Restoranko.Infrastructure.Persistence;

namespace Restoranko.Domains.Ordering.Adapters.Output;

public sealed class OrderRepository(RestorankoDbContext dbContext) : Repository<Order>(dbContext), IOrderRepository
{
    public async Task<Order?> GetDraftOrderForUser(Guid userId, Guid restaurantId) =>
        await DbSet
            .Include(order => order.SupplierOrders)
            .ThenInclude(supplierOrder => supplierOrder.OrderItems)
            .Include(order => order.SupplierOrders)
            .ThenInclude(supplierOrder => supplierOrder.Supplier)
            .FirstOrDefaultAsync(order =>
                order.RestaurantId == restaurantId
                && order.CreatedByUserId == userId
                && order.Status == OrderStatus.Draft);
}
