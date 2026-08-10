using Restoranko.Domains.Ordering.Domain.DomainModelDtos;
using Restoranko.Domains.Ordering.Domain.Models;
using Restoranko.Domains.SupplierProducts.Domain.Models;

namespace Restoranko.Domains.Ordering.Domain.Mappers;

public static class OrderDomainModelMapper
{
    public static CartModelDto ToCartModelDto(this Order order)
    {
        var supplierGroups = order.SupplierOrders
            .Select(supplierOrder =>
            {
                var items = supplierOrder.OrderItems
                    .Select(orderItem => new CartItemModelDto(
                        orderItem.Id,
                        orderItem.SupplierProductId!.Value,
                        orderItem.ProductNameSnapshot,
                        orderItem.UnitSnapshot,
                        orderItem.Quantity,
                        orderItem.UnitPriceAtOrder,
                        orderItem.Quantity * orderItem.UnitPriceAtOrder))
                    .ToList();

                return new CartSupplierGroupModelDto(
                    supplierOrder.SupplierId,
                    supplierOrder.Supplier.CompanyName,
                    supplierOrder.NoteToSupplier,
                    items,
                    items.Sum(item => item.LineTotal));
            })
            .ToList();

        return new CartModelDto(order.Id, order.RestaurantId, supplierGroups, supplierGroups.Sum(group => group.Subtotal));
    }

    public static List<OrderableOfferModelDto> ToOrderableOfferModelDtos(this IEnumerable<SupplierProduct> supplierProducts, TimeOnly currentTime) =>
        supplierProducts
            .Select(supplierProduct => new OrderableOfferModelDto(
                supplierProduct.Product.Id,
                supplierProduct.Product.Name,
                supplierProduct.Product.Category,
                supplierProduct.Product.UnitOfMeasure,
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
