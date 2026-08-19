using Restoranko.Domains.Messaging.Domain.Models;
using Restoranko.Infrastructure.Persistence;

namespace Restoranko.Domains.Messaging.Ports.Output;

public interface IPriceReminderMessageRepository : IRepository<PriceReminderMessage>
{
    Task<IList<PriceReminderMessage>> GetAllPriceRemindersWithSalesRepresentative(Guid supplierId);
}
