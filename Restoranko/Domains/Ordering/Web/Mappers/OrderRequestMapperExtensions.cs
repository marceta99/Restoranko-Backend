using Restoranko.Domains.Ordering.Domain.DomainModelDtos;
using Restoranko.Domains.Ordering.Web.WebDtos;

namespace Restoranko.Domains.Ordering.Web.Mappers;

public static class OrderRequestMapperExtensions
{
    public static CartOrderItemModelDto ToAddItemToDraftModelDto(this AddCartItemRequestDto request) =>
        new(request.SupplierId, request.ProductId, request.Quantity);

}
