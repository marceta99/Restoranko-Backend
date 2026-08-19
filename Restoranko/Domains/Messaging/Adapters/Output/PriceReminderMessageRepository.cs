using Microsoft.EntityFrameworkCore;
using Restoranko.Domains.Messaging.Domain.Models;
using Restoranko.Domains.Messaging.Ports.Output;
using Restoranko.Infrastructure.Persistence;

namespace Restoranko.Domains.Messaging.Adapters.Output;

public sealed class PriceReminderMessageRepository(RestorankoDbContext dbContext)
    : Repository<PriceReminderMessage>(dbContext), IPriceReminderMessageRepository
{
    public async Task<IList<PriceReminderMessage>> GetAllPriceRemindersWithSalesRepresentative(Guid supplierId) =>
        await DbSet
            .Include(reminder => reminder.RelatedSalesRepresentative)
            .Where(reminder => reminder.RelatedSupplierId == supplierId)
            .ToListAsync();
}
