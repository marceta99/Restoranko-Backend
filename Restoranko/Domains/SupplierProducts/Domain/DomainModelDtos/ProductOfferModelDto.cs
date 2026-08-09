using Restoranko.Domains.Products.Domain.Models;

namespace Restoranko.Domains.SupplierProducts.Domain.DomainModelDtos;

public sealed record ProductOfferModelDto(
    Guid ProductId,
    string ProductName,
    ProductCategory Category,
    UnitOfMeasure UnitOfMeasure,
    decimal? CurrentPrice,
    PriceStatus PriceStatus);
