using Restoranko.Domains.SupplierProducts.Domain.DomainModelDtos;
using Restoranko.Domains.SupplierProducts.Web.WebDtos;

namespace Restoranko.Domains.SupplierProducts.Web.Mappers;

public static class SupplierProductResponseMapperExtensions
{
    public static SupplierOfferResponseWebDto ToSupplierOfferResponseWebDto(this SupplierOfferModelDto supplierOfferModelDto) =>
        new(supplierOfferModelDto.SupplierId, supplierOfferModelDto.SupplierCompanyName, supplierOfferModelDto.CurrentPrice, supplierOfferModelDto.PriceStatus);

    public static ProductOfferResponseWebDto ToProductOfferResponseWebDto(this ProductOfferModelDto productOfferModelDto) =>
        new(
            productOfferModelDto.ProductId,
            productOfferModelDto.ProductName,
            productOfferModelDto.Category,
            productOfferModelDto.UnitOfMeasure,
            productOfferModelDto.CurrentPrice,
            productOfferModelDto.PriceStatus);
}
