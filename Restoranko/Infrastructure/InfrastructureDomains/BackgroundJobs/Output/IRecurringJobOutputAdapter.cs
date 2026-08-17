namespace Restoranko.Infrastructure.InfrastructureDomains.BackgroundJobs.Output;

public interface IRecurringJobOutputAdapter
{
    void ScheduleOrUpdatePriceReminder(Guid supplierId, string cronExpression);

    void RemovePriceReminder(Guid supplierId);
}
