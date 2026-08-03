using Restoranko.Domains.Suppliers.Domain.Models;

namespace Restoranko.Domains.Messaging.Domain.Models;

public abstract class OutboundMessage
{
    public Guid Id { get; private set; }
    public Channel Channel { get; private set; }
    public string ToAddress { get; private set; }
    public string Body { get; private set; }
    public MessageStatus Status { get; private set; }
    public string? ProviderMessageId { get; private set; }
    public string? Error { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? SentAt { get; private set; }

    protected OutboundMessage(Channel channel, string toAddress, string body)
    {
        Id = Guid.CreateVersion7();
        Channel = channel;
        ToAddress = toAddress;
        Body = body;
        Status = MessageStatus.Queued;
        CreatedAt = DateTime.UtcNow;
    }

    public void MarkSent(string providerMessageId)
    {
        Status = MessageStatus.Sent;
        ProviderMessageId = providerMessageId;
        SentAt = DateTime.UtcNow;
    }

    public void MarkFailed(string error)
    {
        Status = MessageStatus.Failed;
        Error = error;
    }
}
