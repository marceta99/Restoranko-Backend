using Restoranko.Domains.Products.Domain.Models;
using Restoranko.Domains.Restaurants.Domain.Models;
using Restoranko.Domains.Suppliers.Domain.Models;
using Restoranko.Shared;

namespace Restoranko.Domains.Ordering.Domain.Models;

public sealed class Order
{
    private readonly List<SupplierOrder> _supplierOrders = [];

    public Guid Id { get; private set; }
    public Guid RestaurantId { get; private set; }
    public Restaurant Restaurant { get; private set; } = null!;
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

    public Result Place(TimeOnly currentTime)
    {
        if (Status != OrderStatus.Draft)
        {
            return OrderErrors.OrderNotDraft;
        }

        if (_supplierOrders.Count == 0)
        {
            return OrderErrors.CartIsEmpty;
        }

        // Re-checked here, not just when the item was added: a supplier's cutoff can pass while
        // the cart sits open, and we must not send an order they're no longer taking.
        var closedSupplierOrder = _supplierOrders.FirstOrDefault(supplierOrder =>
            !supplierOrder.Supplier.IsAcceptingOrdersAt(currentTime));
        if (closedSupplierOrder is not null)
        {
            return OrderErrors.SupplierNoLongerAcceptingOrders(closedSupplierOrder.Supplier.CompanyName);
        }

        Status = OrderStatus.Placed;
        PlacedAt = DateTime.UtcNow;

        return Result.Success();
    }

    public Result MarkSupplierOrderDeliveryStatus(Guid supplierId, DeliveryOutcome outcome, string? deliveryNote)
    {
        var supplierOrder = _supplierOrders.FirstOrDefault(supplierOrder => supplierOrder.SupplierId == supplierId);
        if (supplierOrder is null)
        {
            return OrderErrors.SupplierNotInOrder;
        }

        switch (outcome)
        {
            case DeliveryOutcome.PartiallyReceived:
                if (string.IsNullOrWhiteSpace(deliveryNote))
                {
                    return OrderErrors.DeliveryNoteRequiredForPartialReceipt;
                }

                supplierOrder.MarkPartiallyReceived(deliveryNote);
                break;
            case DeliveryOutcome.NotDelivered:
                if (string.IsNullOrWhiteSpace(deliveryNote))
                {
                    return OrderErrors.DeliveryNoteRequiredForNotDelivered;
                }

                supplierOrder.MarkNotDelivered(deliveryNote);
                break;
            default:
                supplierOrder.MarkReceived(deliveryNote);
                break;
        }

        return Result.Success();
    }

    public Result SetNoteToSupplier(Guid supplierId, string? note)
    {
        var supplierOrder = _supplierOrders.FirstOrDefault(supplierOrder => supplierOrder.SupplierId == supplierId);
        if (supplierOrder is null)
        {
            return OrderErrors.CartSupplierGroupNotFound;
        }

        supplierOrder.SetNoteToSupplier(note);

        return Result.Success();
    }

    public void AddItem(
        Supplier supplier,
        Guid salesRepresentativeId,
        Channel channel,
        Guid supplierProductId,
        decimal quantity,
        decimal unitPriceAtOrder,
        string productNameSnapshot,
        UnitOfMeasure unitSnapshot,
        string? productPictureUrlSnapshot)
    {
        var supplierOrder = _supplierOrders.FirstOrDefault(supplierOrder => supplierOrder.SupplierId == supplier.Id);
        if (supplierOrder is null)
        {
            supplierOrder = new SupplierOrder(Id, supplier, salesRepresentativeId, channel);
            _supplierOrders.Add(supplierOrder);
        }

        supplierOrder.AddItem(supplierProductId, quantity, unitPriceAtOrder, productNameSnapshot, unitSnapshot, productPictureUrlSnapshot);
    }

    public Result UpdateItemQuantity(Guid orderItemId, decimal quantity)
    {
        var orderItem = _supplierOrders
            .SelectMany(supplierOrder => supplierOrder.OrderItems)
            .FirstOrDefault(orderItem => orderItem.Id == orderItemId);
        if (orderItem is null)
        {
            return OrderErrors.CartItemNotFound;
        }

        orderItem.SetQuantity(quantity);

        return Result.Success();
    }

    public Result RemoveItem(Guid orderItemId)
    {
        var supplierOrder = _supplierOrders.FirstOrDefault(supplierOrder =>
            supplierOrder.OrderItems.Any(orderItem => orderItem.Id == orderItemId));
        if (supplierOrder is null)
        {
            return OrderErrors.CartItemNotFound;
        }

        supplierOrder.RemoveItem(orderItemId);

        // A supplier group only exists to hold items - once its last item is gone the whole
        // group goes with it, so the cart never shows an empty supplier.
        if (supplierOrder.OrderItems.Count == 0)
        {
            _supplierOrders.Remove(supplierOrder);
        }

        return Result.Success();
    }
}
