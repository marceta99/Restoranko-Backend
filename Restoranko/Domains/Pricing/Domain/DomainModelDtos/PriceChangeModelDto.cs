using Restoranko.Domains.Pricing.Domain.Models;

namespace Restoranko.Domains.Pricing.Domain.DomainModelDtos;

public sealed record PriceChangeModelDto(Guid Id, decimal? OldPrice, decimal NewPrice, DateTime ChangedAt, PriceChangeSource Source);
