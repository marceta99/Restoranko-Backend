using Restoranko.Domains.Ordering.Domain.Models;

namespace Restoranko.Domains.Ordering.Domain.DomainModelDtos;

public sealed record ChainOrderHistoryFilterModelDto(
    Guid? RestaurantId,
    Guid? SupplierId,
    DateOnly? FromDate,
    DateOnly? ToDate,
    DeliveryStatus? Status,
    int Page);
