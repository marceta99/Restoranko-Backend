using Restoranko.Domains.Suppliers.Domain.Models;

namespace Restoranko.Domains.Suppliers.Domain.DomainModelDtos;

public sealed record SalesRepresentativeModelDto(
    Guid Id,
    Guid SupplierId,
    string FullName,
    string PhoneNumber,
    string? Email,
    Channel PreferredChannel);
