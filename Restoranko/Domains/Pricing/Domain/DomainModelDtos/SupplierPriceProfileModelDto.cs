namespace Restoranko.Domains.Pricing.Domain.DomainModelDtos;

public sealed record SupplierPriceProfileModelDto(Guid SupplierId, string SupplierCompanyName, IReadOnlyList<TokenSupplierProductModelDto> Products);
