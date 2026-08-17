using Restoranko.Infrastructure.InfrastructureDomains.BackgroundJobs.Output;

namespace Restoranko.Infrastructure.InfrastructureDomains.BackgroundJobs;

public sealed class BackgroundJobService(IRecurringJobOutputAdapter recurringJobOutputAdapter) : IBackgroundJobService
{
    public void ScheduleOrUpdatePriceReminder(Guid supplierId, string cronExpression) =>
        recurringJobOutputAdapter.ScheduleOrUpdatePriceReminder(supplierId, cronExpression);

    public void RemovePriceReminder(Guid supplierId) =>
        recurringJobOutputAdapter.RemovePriceReminder(supplierId);
}
