using Restoranko.Domains.Ordering.Domain.Models;
using Restoranko.Domains.Products.Domain.Models;
using Restoranko.Domains.Restaurants.Domain.Models;
using Restoranko.Domains.Suppliers.Domain.Models;

namespace Restoranko.Domains.Messaging.Domain.Models;

public sealed class OrderMessage : OutboundMessage
{
    private const string VatNote = "Cene su iskazane bez PDV-a.";

    public Guid RelatedSupplierOrderId { get; private set; }

    public OrderMessage(Guid relatedSupplierOrderId, Channel channel, string toAddress, string body)
        : base(channel, toAddress, body)
    {
        RelatedSupplierOrderId = relatedSupplierOrderId;
    }

    public static OrderMessage CreateOrderMessage(
        Restaurant restaurant,
        SupplierOrder supplierOrder,
        string? creatorPhoneNumber,
        Channel channel,
        string toAddress)
    {
        var body = ComposeBody(restaurant, supplierOrder, creatorPhoneNumber);

        return new OrderMessage(supplierOrder.Id, channel, toAddress, body);
    }

    private static string ComposeBody(Restaurant restaurant, SupplierOrder supplierOrder, string? creatorPhoneNumber)
    {
        var lines = new List<string>
        {
            $"Porudzbina za {restaurant.Name}",
            $"Adresa dostave: {FormatAddress(restaurant.DeliveryAddress)}",
            string.Empty,
            "Stavke:",
        };

        lines.AddRange(supplierOrder.OrderItems.Select(FormatItem));

        if (!string.IsNullOrWhiteSpace(supplierOrder.NoteToSupplier))
        {
            lines.Add(string.Empty);
            lines.Add($"Napomena: {supplierOrder.NoteToSupplier}");
        }

        lines.Add(string.Empty);
        lines.Add(VatNote);

        if (creatorPhoneNumber is not null)
        {
            lines.Add(string.Empty);
            lines.Add($"Za sva pitanja javiti se na broj {creatorPhoneNumber}.");
        }

        return string.Join('\n', lines);
    }

    private static string FormatItem(OrderItem item) =>
        $"- {item.ProductNameSnapshot}: {item.Quantity} {UnitLabel(item.UnitSnapshot)} x {item.UnitPriceAtOrder} = {item.Quantity * item.UnitPriceAtOrder}";

    private static string FormatAddress(Address address) =>
        $"{address.Street}, {address.City} {address.PostalCode}, {address.Country}";

    private static string UnitLabel(UnitOfMeasure unit) =>
        unit switch
        {
            UnitOfMeasure.Kilogram => "kg",
            UnitOfMeasure.Gram => "g",
            UnitOfMeasure.Litre => "l",
            UnitOfMeasure.Millilitre => "ml",
            UnitOfMeasure.Piece => "kom",
            _ => unit.ToString(),
        };
}
