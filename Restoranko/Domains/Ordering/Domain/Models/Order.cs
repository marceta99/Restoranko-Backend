namespace Restoranko.Domains.Ordering.Domain.Models;

public sealed class Order
{
    public Guid Id { get; private set; }
    public Guid RestaurantId { get; private set; }
    public Guid CreatedByUserId { get; private set; }
    public OrderStatus Status { get; private set; }
    public DateTime? PlacedAt { get; private set; }
    public DateTime CreatedAt { get; private set; }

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
