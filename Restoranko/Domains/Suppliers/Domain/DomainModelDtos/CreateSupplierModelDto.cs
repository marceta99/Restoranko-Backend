using Restoranko.Domains.Suppliers.Domain.Models;

namespace Restoranko.Domains.Suppliers.Domain.DomainModelDtos;

public sealed record CreateSupplierModelDto(
    string CompanyName,
    SupplierCategory Category,
    bool IsAllDay,
    TimeOnly? OrderCutoffTime,
    PriceReminderSchedule PriceReminderSchedule,
    IReadOnlyList<CreateSalesRepresentativeModelDto> Representatives);
