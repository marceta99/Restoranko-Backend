using Restoranko.Domains.Products.Domain.DomainModelDtos;
using Restoranko.Domains.Products.Web.WebDtos;

namespace Restoranko.Domains.Products.Web.Mappers;

public static class ProductResponseMapperExtensions
{
    public static ProductResponseWebDto ToProductResponseWebDto(this ProductModelDto productModelDto) =>
        new(productModelDto.Id, productModelDto.Name, productModelDto.Category, productModelDto.UnitOfMeasure);

    public static SupplierOfferResponseWebDto ToSupplierOfferResponseWebDto(this SupplierOfferModelDto supplierOfferModelDto) =>
        new(supplierOfferModelDto.SupplierId, supplierOfferModelDto.SupplierCompanyName, supplierOfferModelDto.CurrentPrice);
}
