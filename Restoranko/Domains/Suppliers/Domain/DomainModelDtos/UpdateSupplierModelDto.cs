using Restoranko.Domains.Suppliers.Domain.Models;

namespace Restoranko.Domains.Suppliers.Domain.DomainModelDtos;

public sealed record UpdateSupplierModelDto(
    string CompanyName,
    SupplierCategory Category,
    bool IsAllDay,
    TimeOnly? OrderCutoffTime,
    PriceReminderSchedule PriceReminderSchedule);
