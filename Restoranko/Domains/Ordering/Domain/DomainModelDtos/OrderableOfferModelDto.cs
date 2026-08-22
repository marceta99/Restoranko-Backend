using Restoranko.Domains.Products.Domain.Models;

namespace Restoranko.Domains.Ordering.Domain.DomainModelDtos;

public sealed record OrderableOfferModelDto(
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
