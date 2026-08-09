using Restoranko.Domains.Products.Domain.DomainModelDtos;
using Restoranko.Domains.Products.Domain.Models;
using Restoranko.Domains.Suppliers.Domain.Models;

namespace Restoranko.Domains.Products.Domain.Mappers;

public static class ProductDomainModelMapper
{
    public static ProductModelDto ToProductModelDto(this Product product) =>
        new(product.Id, product.Name, product.Category, product.UnitOfMeasure);

    public static List<SupplierOfferModelDto> ToSupplierOfferModelDtos(
        this IEnumerable<SupplierProduct> supplierProducts,
        IEnumerable<Supplier> suppliers)
    {
        var suppliersById = suppliers.ToDictionary(supplier => supplier.Id);

        return supplierProducts
            .Select(supplierProduct => new SupplierOfferModelDto(
                supplierProduct.SupplierId,
                suppliersById[supplierProduct.SupplierId].CompanyName,
                supplierProduct.CurrentPrice,
                supplierProduct.CurrentPrice.HasValue ? PriceStatus.Set : PriceStatus.NotSet))
            .ToList();
    }

    public static List<ProductOfferModelDto> ToProductOfferModelDtos(
        this IEnumerable<SupplierProduct> supplierProducts,
        IEnumerable<Product> products)
    {
        var productsById = products.ToDictionary(product => product.Id);

        return supplierProducts
            .Select(supplierProduct =>
            {
                var product = productsById[supplierProduct.ProductId];
                var priceStatus = supplierProduct.CurrentPrice.HasValue ? PriceStatus.Set : PriceStatus.NotSet;
                return new ProductOfferModelDto(product.Id, product.Name, product.Category, product.UnitOfMeasure, supplierProduct.CurrentPrice, priceStatus);
            })
            .ToList();
    }
}
