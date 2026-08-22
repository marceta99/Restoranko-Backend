using Restoranko.Domains.Products.Domain.Models;

namespace Restoranko.Domains.Ordering.Domain.Models;

public sealed class OrderItem
{
    public Guid Id { get; private set; }
    public Guid SupplierOrderId { get; private set; }
    public Guid? SupplierProductId { get; private set; }
    public decimal Quantity { get; private set; }
    public decimal UnitPriceAtOrder { get; private set; }
    public string ProductNameSnapshot { get; private set; } = null!;
    public UnitOfMeasure UnitSnapshot { get; private set; }
    public string? ProductPictureUrlSnapshot { get; private set; }

    private OrderItem() { }

    public OrderItem(
        Guid supplierOrderId,
        Guid supplierProductId,
        decimal quantity,
        decimal unitPriceAtOrder,
        string productNameSnapshot,
        UnitOfMeasure unitSnapshot,
        string? productPictureUrlSnapshot)
    {
        Id = Guid.CreateVersion7();
        SupplierOrderId = supplierOrderId;
        SupplierProductId = supplierProductId;
        Quantity = quantity;
        UnitPriceAtOrder = unitPriceAtOrder;
        ProductNameSnapshot = productNameSnapshot;
        UnitSnapshot = unitSnapshot;
        ProductPictureUrlSnapshot = productPictureUrlSnapshot;
    }

    public void SetQuantity(decimal quantity)
    {
        Quantity = quantity;
    }
}
