using Restoranko.Domains.Ordering.Domain.Models;

namespace Restoranko.Domains.Ordering.Domain.DomainModelDtos;

public sealed record OrderHistoryItemModelDto(
    Guid OrderId,
    Guid RestaurantId,
    string RestaurantName,
    Guid SupplierId,
    string SupplierCompanyName,
    int ItemsCount,
    decimal Total,
    DateTime PlacedAt,
    DeliveryStatus DeliveryStatus,
    string? DeliveryNote);
