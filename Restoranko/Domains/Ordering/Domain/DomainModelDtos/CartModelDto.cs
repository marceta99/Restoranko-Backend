using Restoranko.Domains.Ordering.Domain.Models;
using Restoranko.Domains.Products.Domain.Models;

namespace Restoranko.Domains.Ordering.Domain.DomainModelDtos;

// OrderId is null until the first item is added - no draft Order exists before that.
public sealed record CartModelDto(Guid? OrderId, Guid RestaurantId, IReadOnlyList<CartSupplierGroupModelDto> SupplierGroups, decimal Total)
{
    public static CartModelDto Empty(Guid restaurantId) => new(null, restaurantId, [], 0);
}

public sealed record CartSupplierGroupModelDto(
    Guid SupplierId,
    string SupplierCompanyName,
    string? NoteToSupplier,
    IReadOnlyList<CartItemModelDto> Items,
    decimal Subtotal,
    DeliveryStatus DeliveryStatus,
    string? DeliveryNote);

public sealed record CartItemModelDto(
    Guid Id,
    Guid SupplierProductId,
    string ProductName,
    UnitOfMeasure UnitOfMeasure,
    string? ProductPictureUrl,
    decimal Quantity,
    decimal UnitPrice,
    decimal LineTotal);
