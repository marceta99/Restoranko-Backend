namespace Restoranko.Domains.Ordering.Web.WebDtos;

public sealed record ChainOrderHistoryResponseDto(
    IReadOnlyList<OrderHistoryItemResponseDto> Items,
    decimal TotalSpend,
    int DeliveredCount,
    int InTransitCount,
    int NeedsAttentionCount,
    bool HasMore);
