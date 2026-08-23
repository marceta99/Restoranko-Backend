using Restoranko.Domains.Ordering.Domain.DomainModelDtos;
using Restoranko.Domains.Ordering.Domain.Models;
using Restoranko.Domains.SupplierProducts.Domain.Models;

namespace Restoranko.Domains.Ordering.Domain.Mappers;

public static class OrderDomainModelMapper
{
    public static CartModelDto ToCartModelDto(this Order order)
    {
        var supplierGroups = order.ToSupplierGroupModelDtos();

        return new CartModelDto(order.Id, order.RestaurantId, supplierGroups, supplierGroups.Sum(group => group.Subtotal));
    }

    public static PlacedOrderModelDto ToPlacedOrderModelDto(this Order order)
    {
        var supplierGroups = order.ToSupplierGroupModelDtos();

        return new PlacedOrderModelDto(
            order.Id,
            order.RestaurantId,
            order.PlacedAt!.Value,
            supplierGroups,
            supplierGroups.Sum(group => group.Subtotal));
    }

    private static List<CartSupplierGroupModelDto> ToSupplierGroupModelDtos(this Order order) =>
        order.SupplierOrders
            .Select(supplierOrder =>
            {
                var items = supplierOrder.OrderItems
                    .Select(orderItem => new CartItemModelDto(
                        orderItem.Id,
                        orderItem.SupplierProductId!.Value,
                        orderItem.ProductNameSnapshot,
                        orderItem.UnitSnapshot,
                        orderItem.ProductPictureUrlSnapshot,
                        orderItem.Quantity,
                        orderItem.UnitPriceAtOrder,
                        orderItem.Quantity * orderItem.UnitPriceAtOrder))
                    .ToList();

                return new CartSupplierGroupModelDto(
                    supplierOrder.SupplierId,
                    supplierOrder.Supplier.CompanyName,
                    supplierOrder.NoteToSupplier,
                    items,
                    items.Sum(item => item.LineTotal),
                    supplierOrder.DeliveryStatus,
                    supplierOrder.DeliveryNote);
            })
            .ToList();

    public static List<OrderHistoryItemModelDto> ToOrderHistoryItemModelDtos(this IEnumerable<Order> orders) =>
        orders
            .SelectMany(order => order.SupplierOrders.Select(supplierOrder => new OrderHistoryItemModelDto(
                order.Id,
                order.RestaurantId,
                order.Restaurant.Name,
                supplierOrder.SupplierId,
                supplierOrder.Supplier.CompanyName,
                supplierOrder.OrderItems.Count,
                supplierOrder.OrderItems.Sum(orderItem => orderItem.Quantity * orderItem.UnitPriceAtOrder),
                order.PlacedAt!.Value,
                supplierOrder.DeliveryStatus,
                supplierOrder.DeliveryNote)))
            .OrderByDescending(line => line.PlacedAt)
            .ToList();

    public static List<OrderableOfferModelDto> ToOrderableOfferModelDtos(this IEnumerable<SupplierProduct> supplierProducts, TimeOnly currentTime) =>
        supplierProducts
            .Select(supplierProduct => new OrderableOfferModelDto(
                supplierProduct.Product.Id,
                supplierProduct.Product.Name,
                supplierProduct.Product.Category,
                supplierProduct.Product.UnitOfMeasure,
                supplierProduct.Product.PictureUrl,
                supplierProduct.Supplier.Id,
                supplierProduct.Supplier.CompanyName,
                supplierProduct.CurrentPrice!.Value,
                supplierProduct.Supplier.IsAcceptingOrdersAt(currentTime)
                    ? OrderingWindowStatus.AcceptingOrders
                    : OrderingWindowStatus.NotAcceptingOrdersAtThisTime,
                supplierProduct.Supplier.IsAllDay,
                supplierProduct.Supplier.OrderCutoffTime))
            .OrderBy(offer => offer.Price)
            .ToList();
}
