namespace Restoranko.Domains.Products.Domain.Models;

public sealed class SupplierProduct
{
    public Guid Id { get; private set; }
    public Guid SupplierId { get; private set; }
    public Guid ProductId { get; private set; }
    public decimal? CurrentPrice { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public SupplierProduct(Guid supplierId, Guid productId, decimal? currentPrice = null)
    {
        Id = Guid.CreateVersion7();
        SupplierId = supplierId;
        ProductId = productId;
        CurrentPrice = currentPrice;
        CreatedAt = DateTime.UtcNow;
    }

    public void SetPrice(decimal newPrice)
    {
        CurrentPrice = newPrice;
    }
}
