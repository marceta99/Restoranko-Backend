using Restoranko.Domains.Ordering.Domain.DomainModelDtos;
using Restoranko.Domains.Ordering.Web.WebDtos;

namespace Restoranko.Domains.Ordering.Web.Mappers;

public static class OrderResponseMapperExtensions
{
    public static SearchOfferResponseDto ToSearchOfferResponseDto(this OrderableOfferModelDto orderableOfferModelDto) =>
        new(
            orderableOfferModelDto.ProductId,
            orderableOfferModelDto.ProductName,
            orderableOfferModelDto.Category,
            orderableOfferModelDto.UnitOfMeasure,
            orderableOfferModelDto.ProductPictureUrl,
            orderableOfferModelDto.SupplierId,
            orderableOfferModelDto.SupplierCompanyName,
            orderableOfferModelDto.Price,
            orderableOfferModelDto.Status,
            orderableOfferModelDto.IsAllDay,
            orderableOfferModelDto.OrderCutoffTime);

    public static CartResponseDto ToCartResponseDto(this CartModelDto cartModelDto) =>
        new(
            cartModelDto.OrderId,
            cartModelDto.RestaurantId,
            cartModelDto.SupplierGroups.Select(group => group.ToCartSupplierGroupResponseDto()).ToList(),
            cartModelDto.Total);

    public static PlacedOrderResponseDto ToPlacedOrderResponseDto(this PlacedOrderModelDto placedOrderModelDto) =>
        new(
            placedOrderModelDto.OrderId,
            placedOrderModelDto.RestaurantId,
            placedOrderModelDto.PlacedAt,
            placedOrderModelDto.SupplierGroups.Select(group => group.ToCartSupplierGroupResponseDto()).ToList(),
            placedOrderModelDto.Total);

    private static CartSupplierGroupResponseDto ToCartSupplierGroupResponseDto(this CartSupplierGroupModelDto groupModelDto) =>
        new(
            groupModelDto.SupplierId,
            groupModelDto.SupplierCompanyName,
            groupModelDto.NoteToSupplier,
            groupModelDto.Items.Select(item => item.ToCartItemResponseDto()).ToList(),
            groupModelDto.Subtotal,
            groupModelDto.DeliveryStatus,
            groupModelDto.DeliveryNote);

    private static CartItemResponseDto ToCartItemResponseDto(this CartItemModelDto itemModelDto) =>
        new(
            itemModelDto.Id,
            itemModelDto.SupplierProductId,
            itemModelDto.ProductName,
            itemModelDto.UnitOfMeasure,
            itemModelDto.ProductPictureUrl,
            itemModelDto.Quantity,
            itemModelDto.UnitPrice,
            itemModelDto.LineTotal);
}
