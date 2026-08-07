using Restoranko.Domains.Suppliers.Domain.Models;

namespace Restoranko.Domains.Suppliers.Domain.DomainModelDtos;

public sealed record CreateSalesRepresentativeModelDto(string FullName, string PhoneNumber, string? Email, Channel PreferredChannel);
