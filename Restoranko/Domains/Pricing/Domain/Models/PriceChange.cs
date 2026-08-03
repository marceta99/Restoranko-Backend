namespace Restoranko.Domains.Pricing.Domain.Models;

public sealed class PriceChange
{
    public Guid Id { get; private set; }
    public Guid SupplierProductId { get; private set; }
    public decimal? OldPrice { get; private set; }
    public decimal NewPrice { get; private set; }
    public DateTime ChangedAt { get; private set; }
    public PriceChangeSource Source { get; private set; }
    public Guid? ChangedByUserId { get; private set; }

    public PriceChange(Guid supplierProductId, decimal? oldPrice, decimal newPrice, PriceChangeSource source, Guid? changedByUserId = null)
    {
        Id = Guid.CreateVersion7();
        SupplierProductId = supplierProductId;
        OldPrice = oldPrice;
        NewPrice = newPrice;
        ChangedAt = DateTime.UtcNow;
        Source = source;
        ChangedByUserId = changedByUserId;
    }
}
