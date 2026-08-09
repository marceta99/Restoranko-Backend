using Restoranko.Domains.Products.Domain.DomainModelDtos;
using Restoranko.Domains.Products.Domain.Models;

namespace Restoranko.Domains.Products.Web.WebDtos;

public sealed record ProductOfferResponseWebDto(
    Guid ProductId,
    string ProductName,
    ProductCategory Category,
    UnitOfMeasure UnitOfMeasure,
    decimal? CurrentPrice,
    PriceStatus PriceStatus);
