namespace Restoranko.Domains.Ordering.Domain.DomainModelDtos;

public sealed record PlacedOrderModelDto(
    Guid OrderId,
    Guid RestaurantId,
    DateTime PlacedAt,
    IReadOnlyList<CartSupplierGroupModelDto> SupplierGroups,
    decimal Total);
