using Restoranko.Domains.Ordering.Domain.DomainModelDtos;
using Restoranko.Domains.SupplierProducts.Domain.Models;

namespace Restoranko.Domains.Ordering.Domain.Mappers;

public static class OrderDomainModelMapper
{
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
