namespace Restoranko.Domains.Ordering.Domain.DomainModelDtos;

public sealed record ChainOrderHistoryModelDto(
    IReadOnlyList<OrderHistoryItemModelDto> Lines,
    decimal TotalSpend,
    int DeliveredCount,
    int InTransitCount,
    int NeedsAttentionCount,
    bool HasMore);
