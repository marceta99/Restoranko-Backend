using Restoranko.Domains.Suppliers.Domain.Models;

namespace Restoranko.Domains.Suppliers.Domain.DomainModelDtos;

public sealed record SupplierModelDto(
    Guid Id,
    string CompanyName,
    SupplierCategory Category,
    bool IsAllDay,
    TimeOnly? OrderCutoffTime,
    PriceReminderSchedule PriceReminderSchedule,
    int ProductsCount,
    int RepresentativesCount,
    PrimaryRepresentativeModelDto? PrimaryRepresentative);
