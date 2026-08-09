using Restoranko.Domains.Pricing.Domain.DomainModelDtos;
using Restoranko.Domains.Pricing.Web.WebDtos;

namespace Restoranko.Domains.Pricing.Web.Mappers;

public static class PricingResponseMapperExtensions
{
    public static PriceChangeResponseWebDto ToPriceChangeResponseWebDto(this PriceChangeModelDto priceChangeModelDto) =>
        new(priceChangeModelDto.Id, priceChangeModelDto.OldPrice, priceChangeModelDto.NewPrice, priceChangeModelDto.ChangedAt, priceChangeModelDto.Source);
}
