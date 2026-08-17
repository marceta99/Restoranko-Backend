namespace Restoranko.Infrastructure.InfrastructureDomains.BackgroundJobs;

public interface IBackgroundJobService
{
    void ScheduleOrUpdatePriceReminder(Guid supplierId, string cronExpression);

    void RemovePriceReminder(Guid supplierId);
}
