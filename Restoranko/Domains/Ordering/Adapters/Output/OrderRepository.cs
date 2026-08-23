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

    public async Task<Order?> GetPlacedOrderForRestaurant(Guid orderId, Guid restaurantId) =>
        await DbSet
            .Include(order => order.SupplierOrders)
            .ThenInclude(supplierOrder => supplierOrder.OrderItems)
            .Include(order => order.SupplierOrders)
            .ThenInclude(supplierOrder => supplierOrder.Supplier)
            .FirstOrDefaultAsync(order =>
                order.Id == orderId
                && order.RestaurantId == restaurantId
                && order.Status == OrderStatus.Placed);

    public async Task<IList<Order>> GetOrderHistory(
        Guid restaurantId, DateOnly? fromDate, DateOnly? toDate, Guid? supplierId, DeliveryStatus? status)
    {
        var query = DbSet
            .Include(order => order.SupplierOrders)
            .ThenInclude(supplierOrder => supplierOrder.OrderItems)
            .Include(order => order.SupplierOrders)
            .ThenInclude(supplierOrder => supplierOrder.Supplier)
            .Where(order => order.RestaurantId == restaurantId && order.Status == OrderStatus.Placed);

        if (fromDate is not null)
        {
            var fromDateTime = fromDate.Value.ToDateTime(TimeOnly.MinValue);
            query = query.Where(order => order.PlacedAt >= fromDateTime);
        }

        if (toDate is not null)
        {
            var toDateTime = toDate.Value.ToDateTime(TimeOnly.MaxValue);
            query = query.Where(order => order.PlacedAt <= toDateTime);
        }

        if (supplierId is not null)
        {
            query = query.Where(order => order.SupplierOrders.Any(supplierOrder => supplierOrder.SupplierId == supplierId));
        }

        if (status is not null)
        {
            query = query.Where(order => order.SupplierOrders.Any(supplierOrder => supplierOrder.DeliveryStatus == status));
        }

        return await query
            .OrderByDescending(order => order.PlacedAt)
            .ToListAsync();
    }

    public async Task<IList<Order>> GetChainOrderHistory(IReadOnlyCollection<Guid> restaurantIds, DateOnly? fromDate, DateOnly? toDate)
    {
        var query = DbSet
            .Include(order => order.Restaurant)
            .Include(order => order.SupplierOrders)
            .ThenInclude(supplierOrder => supplierOrder.OrderItems)
            .Include(order => order.SupplierOrders)
            .ThenInclude(supplierOrder => supplierOrder.Supplier)
            .Where(order => restaurantIds.Contains(order.RestaurantId) && order.Status == OrderStatus.Placed);

        if (fromDate is not null)
        {
            var fromDateTime = fromDate.Value.ToDateTime(TimeOnly.MinValue);
            query = query.Where(order => order.PlacedAt >= fromDateTime);
        }

        if (toDate is not null)
        {
            var toDateTime = toDate.Value.ToDateTime(TimeOnly.MaxValue);
            query = query.Where(order => order.PlacedAt <= toDateTime);
        }

        return await query
            .OrderByDescending(order => order.PlacedAt)
            .ToListAsync();
    }
}
