using Restoranko.Domains.Ordering.Domain.Models;
using Restoranko.Domains.Products.Domain.Models;

namespace Restoranko.Domains.Ordering.Web.WebDtos;

public sealed record CartResponseDto(Guid? OrderId, Guid RestaurantId, IReadOnlyList<CartSupplierGroupResponseDto> SupplierGroups, decimal Total);

public sealed record CartSupplierGroupResponseDto(
    Guid SupplierId,
    string SupplierCompanyName,
    string? NoteToSupplier,
    IReadOnlyList<CartItemResponseDto> Items,
    decimal Subtotal,
    DeliveryStatus DeliveryStatus,
    string? DeliveryNote);

public sealed record CartItemResponseDto(
    Guid Id,
    Guid SupplierProductId,
    string ProductName,
    UnitOfMeasure UnitOfMeasure,
    string? ProductPictureUrl,
    decimal Quantity,
    decimal UnitPrice,
    decimal LineTotal);
