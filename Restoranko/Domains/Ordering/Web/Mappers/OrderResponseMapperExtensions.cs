using Restoranko.Domains.Ordering.Domain.DomainModelDtos;
using Restoranko.Domains.Ordering.Web.WebDtos;

namespace Restoranko.Domains.Ordering.Web.Mappers;

public static class OrderResponseMapperExtensions
{
    public static OrderableOfferResponseWebDto ToOrderableOfferResponseWebDto(this OrderableOfferModelDto orderableOfferModelDto) =>
        new(
            orderableOfferModelDto.ProductId,
            orderableOfferModelDto.ProductName,
            orderableOfferModelDto.Category,
            orderableOfferModelDto.UnitOfMeasure,
            orderableOfferModelDto.SupplierId,
            orderableOfferModelDto.SupplierCompanyName,
            orderableOfferModelDto.Price,
            orderableOfferModelDto.Status,
            orderableOfferModelDto.IsAllDay,
            orderableOfferModelDto.OrderCutoffTime);
}
