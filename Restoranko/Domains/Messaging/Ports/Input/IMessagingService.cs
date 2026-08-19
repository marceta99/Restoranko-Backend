using Restoranko.Domains.Messaging.Domain.DomainModelDtos;
using Restoranko.Domains.Ordering.Domain.Models;
using Restoranko.Domains.Restaurants.Domain.Models;

namespace Restoranko.Domains.Messaging.Ports.Input;

public interface IMessagingService
{
    Task SendOrderMessages(Restaurant restaurant, string? creatorPhoneNumber, IReadOnlyCollection<SupplierOrder> supplierOrders);

    Task SendPriceReminders(Guid supplierId);

    Task<IReadOnlyList<PriceReminderModelDto>> GetPriceReminderHistory(Guid supplierId);
}
