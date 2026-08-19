using Restoranko.Domains.Ordering.Domain.Models;

namespace Restoranko.Domains.Ordering.Domain.DomainModelDtos;

public sealed record OrderHistoryFilterModelDto(
    DateOnly? FromDate,
    DateOnly? ToDate,
    Guid? SupplierId,
    DeliveryStatus? Status,
    decimal? MinPrice,
    decimal? MaxPrice);
