namespace Restoranko.Domains.SupplierProducts.Domain.DomainModelDtos;

public sealed record SupplierOfferModelDto(Guid SupplierId, string SupplierCompanyName, decimal? CurrentPrice, PriceStatus PriceStatus);
