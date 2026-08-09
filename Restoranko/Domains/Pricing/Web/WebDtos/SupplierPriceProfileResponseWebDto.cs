namespace Restoranko.Domains.Pricing.Web.WebDtos;

public sealed record SupplierPriceProfileResponseWebDto(Guid SupplierId, string SupplierCompanyName, IReadOnlyList<TokenSupplierProductResponseWebDto> Products);
