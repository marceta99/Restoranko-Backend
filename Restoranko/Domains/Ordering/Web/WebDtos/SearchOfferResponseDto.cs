using Restoranko.Domains.Ordering.Domain.DomainModelDtos;
using Restoranko.Domains.Products.Domain.Models;

namespace Restoranko.Domains.Ordering.Web.WebDtos;

public sealed record SearchOfferResponseDto(
    Guid ProductId,
    string ProductName,
    ProductCategory Category,
    UnitOfMeasure UnitOfMeasure,
    string? ProductPictureUrl,
    Guid SupplierId,
    string SupplierCompanyName,
    decimal Price,
    OrderingWindowStatus Status,
    bool IsAllDay,
    TimeOnly? OrderCutoffTime);
