using Restoranko.Domains.Suppliers.Domain.Models;

namespace Restoranko.Domains.Suppliers.Dtos;

public sealed record PriceReminderScheduleDto(
    bool RemindersEnabled,
    ReminderFrequency Frequency,
    DayOfWeek? DayOfWeek,
    int? DayOfMonth,
    TimeOnly TimeOfDay);
