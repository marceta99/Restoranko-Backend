namespace Restoranko.Domains.Ordering.Web.WebDtos;

public sealed record PlacedOrderResponseDto(
    Guid OrderId,
    Guid RestaurantId,
    DateTime PlacedAt,
    IReadOnlyList<CartSupplierGroupResponseDto> SupplierGroups,
    decimal Total);
