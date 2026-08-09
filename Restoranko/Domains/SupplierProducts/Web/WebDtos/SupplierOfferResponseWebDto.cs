using Restoranko.Domains.SupplierProducts.Domain.DomainModelDtos;

namespace Restoranko.Domains.SupplierProducts.Web.WebDtos;

public sealed record SupplierOfferResponseWebDto(Guid SupplierId, string SupplierCompanyName, decimal? CurrentPrice, PriceStatus PriceStatus);
