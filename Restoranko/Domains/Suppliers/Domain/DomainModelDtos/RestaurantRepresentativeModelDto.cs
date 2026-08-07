namespace Restoranko.Domains.Suppliers.Domain.DomainModelDtos;

public sealed record RestaurantRepresentativeModelDto(
    Guid RestaurantId,
    string RestaurantName,
    Guid? SalesRepresentativeId,
    string? SalesRepresentativeFullName);
