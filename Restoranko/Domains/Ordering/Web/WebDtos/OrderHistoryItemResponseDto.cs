using Restoranko.Domains.Ordering.Domain.Models;

namespace Restoranko.Domains.Ordering.Web.WebDtos;

public sealed record OrderHistoryItemResponseDto(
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
