using Restoranko.Domains.Suppliers.Domain.Models;

namespace Restoranko.Domains.Messaging.Domain.Models;

public sealed class PriceReminderMessage : OutboundMessage
{
    public Guid RelatedSupplierId { get; private set; }
    public Guid RelatedSalesRepresentativeId { get; private set; }
    public SalesRepresentative RelatedSalesRepresentative { get; private set; } = null!;

    public PriceReminderMessage(Guid relatedSupplierId, Guid relatedSalesRepresentativeId, Channel channel, string toAddress, string body)
        : base(channel, toAddress, body)
    {
        RelatedSupplierId = relatedSupplierId;
        RelatedSalesRepresentativeId = relatedSalesRepresentativeId;
    }

    public static PriceReminderMessage CreatePriceReminderMessage(
        Supplier supplier, Guid salesRepresentativeId, string magicLinkUrl, Channel channel, string toAddress)
    {
        var body = ComposeBody(supplier, magicLinkUrl);

        return new PriceReminderMessage(supplier.Id, salesRepresentativeId, channel, toAddress, body);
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
