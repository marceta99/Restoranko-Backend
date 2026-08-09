using Restoranko.Domains.Products.Domain.Models;
using Restoranko.Domains.SupplierProducts.Domain.DomainModelDtos;

namespace Restoranko.Domains.SupplierProducts.Web.WebDtos;

public sealed record ProductOfferResponseWebDto(
    Guid ProductId,
    string ProductName,
    ProductCategory Category,
    UnitOfMeasure UnitOfMeasure,
    decimal? CurrentPrice,
    PriceStatus PriceStatus);
