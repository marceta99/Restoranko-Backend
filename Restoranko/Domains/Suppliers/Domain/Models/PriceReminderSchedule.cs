namespace Restoranko.Domains.Suppliers.Domain.Models;

public sealed record PriceReminderSchedule(
    bool RemindersEnabled,
    ReminderFrequency Frequency,
    DayOfWeek? DayOfWeek,
    int? DayOfMonth,
    TimeOnly TimeOfDay)
{
    public string ToCronExpression() => Frequency switch
    {
        ReminderFrequency.Weekly => $"{TimeOfDay.Minute} {TimeOfDay.Hour} * * {(int)(DayOfWeek
            ?? throw new InvalidOperationException("Weekly reminder schedule requires DayOfWeek."))}",
        ReminderFrequency.Monthly => $"{TimeOfDay.Minute} {TimeOfDay.Hour} {DayOfMonth
            ?? throw new InvalidOperationException("Monthly reminder schedule requires DayOfMonth.")} * *",
        _ => throw new InvalidOperationException($"Unknown ReminderFrequency: {Frequency}"),
    };
}
