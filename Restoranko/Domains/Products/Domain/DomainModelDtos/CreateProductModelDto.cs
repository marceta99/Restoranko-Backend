using Restoranko.Domains.Products.Domain.Models;

namespace Restoranko.Domains.Products.Domain.DomainModelDtos;

public sealed record CreateProductModelDto(string Name, ProductCategory Category, UnitOfMeasure UnitOfMeasure, ProductPictureUploadModelDto? Picture);
