using Restoranko.Domains.Suppliers.Domain.Models;

namespace Restoranko.Domains.Ordering.Domain.Models;

public sealed class SupplierOrder
{
    private readonly List<OrderItem> _orderItems = [];

    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public Guid SupplierId { get; private set; }
    public Guid SalesRepresentativeId { get; private set; }
    public string? NoteToSupplier { get; private set; }
    public DeliveryStatus DeliveryStatus { get; private set; }
    public string? DeliveryNote { get; private set; }
    public Channel Channel { get; private set; }
    public DateTime? SentAt { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public IReadOnlyCollection<OrderItem> OrderItems => _orderItems.AsReadOnly();

    public SupplierOrder(Guid orderId, Guid supplierId, Guid salesRepresentativeId, Channel channel, string? noteToSupplier = null)
    {
        Id = Guid.CreateVersion7();
        OrderId = orderId;
        SupplierId = supplierId;
        SalesRepresentativeId = salesRepresentativeId;
        NoteToSupplier = noteToSupplier;
        DeliveryStatus = DeliveryStatus.OrderMessageSentToSupplier;
        Channel = channel;
        CreatedAt = DateTime.UtcNow;
    }

    public void MarkSent()
    {
        SentAt = DateTime.UtcNow;
    }

    public void MarkReceived(string? deliveryNote = null)
    {
        DeliveryStatus = DeliveryStatus.RestaurantReceivedOrder;
        DeliveryNote = deliveryNote;
    }

    public void MarkPartiallyReceived(string deliveryNote)
    {
        DeliveryStatus = DeliveryStatus.RestaurantPartiallyReceivedOrder;
        DeliveryNote = deliveryNote;
    }
}
