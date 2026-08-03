using Restoranko.Domains.Suppliers.Domain.Models;

namespace Restoranko.Domains.Messaging.Domain.Models;

public sealed class PriceReminderMessage : OutboundMessage
{
    public Guid RelatedSupplierId { get; private set; }

    public PriceReminderMessage(Guid relatedSupplierId, Channel channel, string toAddress, string body)
        : base(channel, toAddress, body)
    {
        RelatedSupplierId = relatedSupplierId;
    }
}
