using Restoranko.Domains.Pricing.Domain.DomainModelDtos;
using Restoranko.Domains.Pricing.Web.WebDtos;

namespace Restoranko.Domains.Pricing.Web.Mappers;

public static class PricingResponseMapperExtensions
{
    public static PriceChangeResponseWebDto ToPriceChangeResponseWebDto(this PriceChangeModelDto priceChangeModelDto) =>
        new(priceChangeModelDto.Id, priceChangeModelDto.OldPrice, priceChangeModelDto.NewPrice, priceChangeModelDto.ChangedAt, priceChangeModelDto.Source);

    public static TokenSupplierProductResponseWebDto ToTokenSupplierProductResponseWebDto(this TokenSupplierProductModelDto tokenSupplierProductModelDto) =>
        new(
            tokenSupplierProductModelDto.ProductId,
            tokenSupplierProductModelDto.ProductName,
            tokenSupplierProductModelDto.Category,
            tokenSupplierProductModelDto.UnitOfMeasure,
            tokenSupplierProductModelDto.CurrentPrice);

    public static SupplierPriceProfileResponseWebDto ToSupplierPriceProfileResponseWebDto(this SupplierPriceProfileModelDto supplierPriceProfileModelDto) =>
        new(
            supplierPriceProfileModelDto.SupplierId,
            supplierPriceProfileModelDto.SupplierCompanyName,
            supplierPriceProfileModelDto.Products.Select(product => product.ToTokenSupplierProductResponseWebDto()).ToList());
}
