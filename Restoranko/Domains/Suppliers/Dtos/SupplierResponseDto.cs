using Restoranko.Domains.Suppliers.Domain.Models;

namespace Restoranko.Domains.Suppliers.Dtos;

public sealed record SupplierResponseDto(
    Guid Id,
    string CompanyName,
    SupplierCategory Category,
    bool IsAllDay,
    TimeOnly? OrderCutoffTime,
    PriceReminderScheduleDto PriceReminderSchedule);
