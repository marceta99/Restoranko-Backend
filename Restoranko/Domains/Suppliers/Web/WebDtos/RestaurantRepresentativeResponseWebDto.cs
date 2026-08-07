namespace Restoranko.Domains.Suppliers.Web.WebDtos;

public sealed record RestaurantRepresentativeResponseWebDto(
    Guid RestaurantId,
    string RestaurantName,
    Guid? SalesRepresentativeId,
    string? SalesRepresentativeFullName);
