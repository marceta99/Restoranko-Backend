using Restoranko.Domains.Products.Domain.DomainModelDtos;
using Restoranko.Domains.Products.Web.WebDtos;

namespace Restoranko.Domains.Products.Web.Mappers;

public static class ProductRequestMapperExtensions
{
    public static CreateProductModelDto ToCreateProductModelDto(this CreateProductRequestWebDto request) =>
        new(request.Name, request.Category, request.UnitOfMeasure);

    public static UpdateProductModelDto ToUpdateProductModelDto(this UpdateProductRequestWebDto request) =>
        new(request.Name, request.Category, request.UnitOfMeasure);
}
