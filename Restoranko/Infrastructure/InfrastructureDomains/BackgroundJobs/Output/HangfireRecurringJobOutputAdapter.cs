using Hangfire;

namespace Restoranko.Infrastructure.InfrastructureDomains.BackgroundJobs.Output;

public sealed class HangfireRecurringJobOutputAdapter : IRecurringJobOutputAdapter
{
    private static readonly TimeZoneInfo BelgradeTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Belgrade");

    public void ScheduleOrUpdatePriceReminder(Guid supplierId, string cronExpression) =>
        RecurringJob.AddOrUpdate<PriceReminderJob>(
            RecurringJobId(supplierId),
            job => job.SendReminder(supplierId),
            cronExpression,
            new RecurringJobOptions { TimeZone = BelgradeTimeZone });

    public void RemovePriceReminder(Guid supplierId) => RecurringJob.RemoveIfExists(RecurringJobId(supplierId));

    private static string RecurringJobId(Guid supplierId) => $"price-reminder-{supplierId}";
}
