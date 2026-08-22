using Restoranko.Domains.Products.Domain.DomainModelDtos;
using Restoranko.Domains.Products.Web.WebDtos;

namespace Restoranko.Domains.Products.Web.Mappers;

public static class ProductRequestMapperExtensions
{
    public static CreateProductModelDto ToCreateProductModelDto(this CreateProductRequestWebDto request)
    {
        ProductPictureUploadModelDto? picture = request.Picture is null
            ? null
            : new ProductPictureUploadModelDto(request.Picture.OpenReadStream(), request.Picture.FileName, request.Picture.ContentType, request.Picture.Length);

        return new CreateProductModelDto(request.Name, request.Category, request.UnitOfMeasure, picture);
    }

    public static UpdateProductModelDto ToUpdateProductModelDto(this UpdateProductRequestWebDto request)
    {
        ProductPictureUploadModelDto? picture = request.Picture is null
            ? null
            : new ProductPictureUploadModelDto(request.Picture.OpenReadStream(), request.Picture.FileName, request.Picture.ContentType, request.Picture.Length);

        return new UpdateProductModelDto(request.Name, request.Category, request.UnitOfMeasure, picture);
    }
}
