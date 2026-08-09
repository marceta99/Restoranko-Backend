namespace Restoranko.Domains.Products.Domain.DomainModelDtos;

public sealed record SupplierOfferModelDto(Guid SupplierId, string SupplierCompanyName, decimal? CurrentPrice, PriceStatus PriceStatus);
