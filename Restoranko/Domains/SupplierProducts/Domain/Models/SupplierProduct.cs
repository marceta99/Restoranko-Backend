using Restoranko.Domains.Products.Domain.Models;
using Restoranko.Domains.Suppliers.Domain.Models;

namespace Restoranko.Domains.SupplierProducts.Domain.Models;

public sealed class SupplierProduct
{
    public Guid Id { get; private set; }
    public Guid SupplierId { get; private set; }
    public Supplier Supplier { get; private set; } = null!;
    public Guid ProductId { get; private set; }
    public Product Product { get; private set; } = null!;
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
