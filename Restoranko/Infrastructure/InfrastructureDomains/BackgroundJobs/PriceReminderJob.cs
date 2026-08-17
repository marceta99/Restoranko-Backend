using Restoranko.Domains.Messaging.Ports.Input;

namespace Restoranko.Infrastructure.InfrastructureDomains.BackgroundJobs;

public sealed class PriceReminderJob(IMessagingService messagingService)
{
    public Task SendReminder(Guid supplierId) => messagingService.SendPriceReminders(supplierId);
}
