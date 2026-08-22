using Restoranko.Domains.Products.Domain.Models;

namespace Restoranko.Domains.Products.Domain.DomainModelDtos;

public sealed record ProductModelDto(Guid Id, string Name, ProductCategory Category, UnitOfMeasure UnitOfMeasure, string? PictureUrl);
