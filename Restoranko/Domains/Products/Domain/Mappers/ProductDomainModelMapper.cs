using Restoranko.Domains.Products.Domain.DomainModelDtos;
using Restoranko.Domains.Products.Domain.Models;

namespace Restoranko.Domains.Products.Domain.Mappers;

public static class ProductDomainModelMapper
{
    public static ProductModelDto ToProductModelDto(this Product product) =>
        new(product.Id, product.Name, product.Category, product.UnitOfMeasure, product.PictureUrl);
}
