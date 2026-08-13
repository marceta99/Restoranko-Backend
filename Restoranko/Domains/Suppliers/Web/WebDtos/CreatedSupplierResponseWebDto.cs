namespace Restoranko.Domains.Suppliers.Web.WebDtos;

public sealed record CreatedSupplierResponseWebDto(SupplierResponseWebDto Supplier, IReadOnlyList<SalesRepresentativeResponseWebDto> Representatives);
