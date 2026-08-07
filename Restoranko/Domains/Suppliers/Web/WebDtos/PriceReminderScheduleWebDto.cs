using Restoranko.Domains.Suppliers.Domain.Models;

namespace Restoranko.Domains.Suppliers.Web.WebDtos;

public sealed record PriceReminderScheduleWebDto(
    bool RemindersEnabled,
    ReminderFrequency Frequency,
    DayOfWeek? DayOfWeek,
    int? DayOfMonth,
    TimeOnly TimeOfDay);
