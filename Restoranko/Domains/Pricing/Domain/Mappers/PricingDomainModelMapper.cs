using Restoranko.Domains.Pricing.Domain.DomainModelDtos;
using Restoranko.Domains.Pricing.Domain.Models;
using Restoranko.Domains.SupplierProducts.Domain.Models;
using Restoranko.Domains.Suppliers.Domain.Models;

namespace Restoranko.Domains.Pricing.Domain.Mappers;

public static class PricingDomainModelMapper
{
    public static PriceChangeModelDto ToPriceChangeModelDto(this PriceChange priceChange) =>
        new(priceChange.Id, priceChange.OldPrice, priceChange.NewPrice, priceChange.ChangedAt, priceChange.Source);

    public static SupplierPriceProfileModelDto ToSupplierPriceProfileModelDto(this Supplier supplier, IEnumerable<SupplierProduct> supplierProducts)
    {
        var tokenSupplierProducts = supplierProducts
            .Select(supplierProduct => new TokenSupplierProductModelDto(
                supplierProduct.Product.Id,
                supplierProduct.Product.Name,
                supplierProduct.Product.Category,
                supplierProduct.Product.UnitOfMeasure,
                supplierProduct.CurrentPrice))
            .ToList();

        return new SupplierPriceProfileModelDto(supplier.Id, supplier.CompanyName, tokenSupplierProducts);
    }
}
