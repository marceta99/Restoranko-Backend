namespace Restoranko.Domains.Suppliers.Domain.Models;

public sealed record PriceReminderSchedule(
    bool RemindersEnabled,
    ReminderFrequency Frequency,
    DayOfWeek? DayOfWeek,
    int? DayOfMonth,
    TimeOnly TimeOfDay);
