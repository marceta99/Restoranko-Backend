using Restoranko.Domains.Suppliers.Domain.Models;

namespace Restoranko.Domains.Suppliers.Web.WebDtos;

public sealed record CreateSupplierRequestWebDto(
    string CompanyName,
    SupplierCategory Category,
    bool IsAllDay,
    TimeOnly? OrderCutoffTime,
    PriceReminderScheduleWebDto PriceReminderSchedule,
    IReadOnlyList<CreateSalesRepresentativeRequestWebDto> Representatives);
