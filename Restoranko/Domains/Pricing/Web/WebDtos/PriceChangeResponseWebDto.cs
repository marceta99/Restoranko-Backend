using Restoranko.Domains.Pricing.Domain.Models;

namespace Restoranko.Domains.Pricing.Web.WebDtos;

public sealed record PriceChangeResponseWebDto(Guid Id, decimal? OldPrice, decimal NewPrice, DateTime ChangedAt, PriceChangeSource Source);
