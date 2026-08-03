using Restoranko.Domains.Suppliers.Domain.Models;

namespace Restoranko.Domains.Messaging.Domain.Models;

public sealed class OrderMessage : OutboundMessage
{
    public Guid RelatedSupplierOrderId { get; private set; }

    public OrderMessage(Guid relatedSupplierOrderId, Channel channel, string toAddress, string body)
        : base(channel, toAddress, body)
    {
        RelatedSupplierOrderId = relatedSupplierOrderId;
    }
}
