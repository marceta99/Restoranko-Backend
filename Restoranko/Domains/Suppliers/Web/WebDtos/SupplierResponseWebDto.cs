using Restoranko.Domains.Suppliers.Domain.Models;

namespace Restoranko.Domains.Suppliers.Web.WebDtos;

public sealed record SupplierResponseWebDto(
    Guid Id,
    string CompanyName,
    SupplierCategory Category,
    bool IsAllDay,
    TimeOnly? OrderCutoffTime,
    PriceReminderScheduleWebDto PriceReminderSchedule,
    int ProductsCount,
    int RepresentativesCount,
    PrimaryRepresentativeResponseWebDto? PrimaryRepresentative);
