namespace Restoranko.Shared;

// Ordering windows and reminder schedules are all expressed as local wall-clock times
// (e.g. Supplier.OrderCutoffTime) with no timezone attached - this is the one place that
// timezone gets applied when comparing against "now". Reused by the Milestone 10 reminder
// cron, which needs the same conversion.
public static class BelgradeTime
{
    private static readonly TimeZoneInfo TimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Belgrade");

    public static DateTime Now => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZone);
}
