using Restoranko.Domains.Products.Domain.Models;

namespace Restoranko.Domains.Pricing.Domain.DomainModelDtos;

public sealed record TokenSupplierProductModelDto(
    Guid ProductId,
    string ProductName,
    ProductCategory Category,
    UnitOfMeasure UnitOfMeasure,
    decimal? CurrentPrice);
