using Restoranko.Domains.Products.Domain.Models;

namespace Restoranko.Domains.Products.Web.WebDtos;

public sealed record ProductResponseWebDto(Guid Id, string Name, ProductCategory Category, UnitOfMeasure UnitOfMeasure, string? PictureUrl);
