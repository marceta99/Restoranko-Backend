using Restoranko.Domains.Products.Domain.Models;

namespace Restoranko.Domains.Pricing.Web.WebDtos;

public sealed record TokenSupplierProductResponseWebDto(
    Guid ProductId,
    string ProductName,
    ProductCategory Category,
    UnitOfMeasure UnitOfMeasure,
    decimal? CurrentPrice);
