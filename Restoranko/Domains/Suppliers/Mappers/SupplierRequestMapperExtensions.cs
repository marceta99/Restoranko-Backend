using Restoranko.Domains.Suppliers.Domain.Models;
using Restoranko.Domains.Suppliers.Dtos;

namespace Restoranko.Domains.Suppliers.Mappers;

public static class SupplierRequestMapperExtensions
{
    public static PriceReminderSchedule ToPriceReminderSchedule(this PriceReminderScheduleDto scheduleDto) =>
        new(scheduleDto.RemindersEnabled, scheduleDto.Frequency, scheduleDto.DayOfWeek, scheduleDto.DayOfMonth, scheduleDto.TimeOfDay);
}
