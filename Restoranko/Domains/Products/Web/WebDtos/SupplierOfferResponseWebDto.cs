using Restoranko.Domains.Products.Domain.DomainModelDtos;

namespace Restoranko.Domains.Products.Web.WebDtos;

public sealed record SupplierOfferResponseWebDto(Guid SupplierId, string SupplierCompanyName, decimal? CurrentPrice, PriceStatus PriceStatus);
