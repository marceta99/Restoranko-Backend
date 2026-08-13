namespace Restoranko.Domains.Suppliers.Domain.DomainModelDtos;

public sealed record CreatedSupplierModelDto(SupplierModelDto Supplier, IReadOnlyList<SalesRepresentativeModelDto> Representatives);
