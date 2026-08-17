using System.Diagnostics.CodeAnalysis;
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

    public static PriceReminderMessage CreatePriceReminderMessage(Supplier supplier, string magicLinkUrl, Channel channel, string toAddress)
    {
        var body = ComposeBody(supplier, magicLinkUrl);

        return new PriceReminderMessage(supplier.Id, channel, toAddress, body);
    }

    private static string ComposeBody(Supplier supplier, string magicLinkUrl)
    {
        var lines = new List<string>
        {
            $"Podsetnik za azuriranje cena - {supplier.CompanyName}",
            string.Empty,
            "Molimo vas da azurirate cene proizvoda putem sledeceg linka:",
            magicLinkUrl,
        };

        return string.Join('\n', lines);
    }
}
