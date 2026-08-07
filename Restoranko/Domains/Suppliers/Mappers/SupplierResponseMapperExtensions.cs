using Restoranko.Domains.Suppliers.Domain.Models;
using Restoranko.Domains.Suppliers.Dtos;

namespace Restoranko.Domains.Suppliers.Mappers;

public static class SupplierResponseMapperExtensions
{
    public static PriceReminderScheduleDto ToPriceReminderScheduleDto(this PriceReminderSchedule schedule) =>
        new(schedule.RemindersEnabled, schedule.Frequency, schedule.DayOfWeek, schedule.DayOfMonth, schedule.TimeOfDay);

    public static SupplierResponseDto ToSupplierResponseDto(this Supplier supplier) =>
        new(
            supplier.Id,
            supplier.CompanyName,
            supplier.Category,
            supplier.IsAllDay,
            supplier.OrderCutoffTime,
            supplier.PriceReminderSchedule.ToPriceReminderScheduleDto());
}
