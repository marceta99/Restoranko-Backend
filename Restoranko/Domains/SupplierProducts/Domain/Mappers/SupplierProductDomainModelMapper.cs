using Restoranko.Domains.SupplierProducts.Domain.DomainModelDtos;
using Restoranko.Domains.SupplierProducts.Domain.Models;

namespace Restoranko.Domains.SupplierProducts.Domain.Mappers;

public static class SupplierProductDomainModelMapper
{
    public static List<SupplierOfferModelDto> ToSupplierOfferModelDtos(this IEnumerable<SupplierProduct> supplierProducts) =>
        supplierProducts
            .Select(supplierProduct => new SupplierOfferModelDto(
                supplierProduct.Supplier.Id,
                supplierProduct.Supplier.CompanyName,
                supplierProduct.CurrentPrice,
                supplierProduct.CurrentPrice.HasValue ? PriceStatus.Set : PriceStatus.NotSet))
            .ToList();

    public static List<ProductOfferModelDto> ToProductOfferModelDtos(this IEnumerable<SupplierProduct> supplierProducts) =>
        supplierProducts
            .Select(supplierProduct =>
            {
                var priceStatus = supplierProduct.CurrentPrice.HasValue ? PriceStatus.Set : PriceStatus.NotSet;
                return new ProductOfferModelDto(
                    supplierProduct.Product.Id,
                    supplierProduct.Product.Name,
                    supplierProduct.Product.Category,
                    supplierProduct.Product.UnitOfMeasure,
                    supplierProduct.CurrentPrice,
                    priceStatus);
            })
            .ToList();
}
