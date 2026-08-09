using Restoranko.Domains.Pricing.Domain.DomainModelDtos;
using Restoranko.Domains.Pricing.Domain.Models;

namespace Restoranko.Domains.Pricing.Domain.Mappers;

public static class PricingDomainModelMapper
{
    public static PriceChangeModelDto ToPriceChangeModelDto(this PriceChange priceChange) =>
        new(priceChange.Id, priceChange.OldPrice, priceChange.NewPrice, priceChange.ChangedAt, priceChange.Source);
}
