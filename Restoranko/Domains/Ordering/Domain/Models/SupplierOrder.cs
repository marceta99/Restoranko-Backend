using Restoranko.Domains.Products.Domain.Models;
using Restoranko.Domains.Suppliers.Domain.Models;

namespace Restoranko.Domains.Ordering.Domain.Models;

public sealed class SupplierOrder
{
    private readonly List<OrderItem> _orderItems = [];

    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public Guid SupplierId { get; private set; }
    public Supplier Supplier { get; private set; } = null!;
    public Guid SalesRepresentativeId { get; private set; }
    public string? NoteToSupplier { get; private set; }
    public DeliveryStatus DeliveryStatus { get; private set; }
    public string? DeliveryNote { get; private set; }
    public Channel Channel { get; private set; }
    public DateTime? SentAt { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public IReadOnlyCollection<OrderItem> OrderItems => _orderItems.AsReadOnly();

    private SupplierOrder() { }

    public SupplierOrder(Guid orderId, Supplier supplier, Guid salesRepresentativeId, Channel channel, string? noteToSupplier = null)
    {
        Id = Guid.CreateVersion7();
        OrderId = orderId;
        SupplierId = supplier.Id;
        Supplier = supplier;
        SalesRepresentativeId = salesRepresentativeId;
        NoteToSupplier = noteToSupplier;
        DeliveryStatus = DeliveryStatus.InsideCart;
        Channel = channel;
        CreatedAt = DateTime.UtcNow;
    }

    public void MarkSent()
    {
        DeliveryStatus = DeliveryStatus.OrderMessageSentToSupplier;
        SentAt = DateTime.UtcNow;
    }

    public void MarkSendFailed()
    {
        DeliveryStatus = DeliveryStatus.OrderMessageSentToSupplierFailed;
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

    public void MarkNotDelivered(string deliveryNote)
    {
        DeliveryStatus = DeliveryStatus.RestaurantDidNotReceiveOrder;
        DeliveryNote = deliveryNote;
    }

    public void AddItem(
        Guid supplierProductId,
        decimal quantity,
        decimal unitPriceAtOrder,
        string productNameSnapshot,
        UnitOfMeasure unitSnapshot,
        string? productPictureUrlSnapshot)
    {
        _orderItems.Add(new OrderItem(
            Id, supplierProductId, quantity, unitPriceAtOrder, productNameSnapshot, unitSnapshot, productPictureUrlSnapshot));
    }

    public void RemoveItem(Guid orderItemId)
    {
        _orderItems.RemoveAll(orderItem => orderItem.Id == orderItemId);
    }

    public void SetNoteToSupplier(string? noteToSupplier)
    {
        NoteToSupplier = noteToSupplier;
    }
}
