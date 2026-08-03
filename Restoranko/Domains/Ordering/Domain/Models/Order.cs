namespace Restoranko.Domains.Ordering.Domain.Models;

public sealed class Order
{
    private readonly List<SupplierOrder> _supplierOrders = [];

    public Guid Id { get; private set; }
    public Guid RestaurantId { get; private set; }
    public Guid CreatedByUserId { get; private set; }
    public OrderStatus Status { get; private set; }
    public DateTime? PlacedAt { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public IReadOnlyCollection<SupplierOrder> SupplierOrders => _supplierOrders.AsReadOnly();

    public Order(Guid restaurantId, Guid createdByUserId)
    {
        Id = Guid.CreateVersion7();
        RestaurantId = restaurantId;
        CreatedByUserId = createdByUserId;
        Status = OrderStatus.Draft;
        CreatedAt = DateTime.UtcNow;
    }

    public void Place()
    {
        Status = OrderStatus.Placed;
        PlacedAt = DateTime.UtcNow;
    }
}
