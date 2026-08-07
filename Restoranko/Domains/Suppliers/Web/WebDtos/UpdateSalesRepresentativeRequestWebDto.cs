using Restoranko.Domains.Suppliers.Domain.Models;

namespace Restoranko.Domains.Suppliers.Web.WebDtos;

public sealed record UpdateSalesRepresentativeRequestWebDto(string FullName, string PhoneNumber, string? Email, Channel PreferredChannel);
