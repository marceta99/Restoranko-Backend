using Restoranko.Domains.Messaging.Domain.Errors;
using Restoranko.Domains.Messaging.Domain.Models;
using Restoranko.Domains.Messaging.Ports.Input;
using Restoranko.Domains.Ordering.Domain.Models;
using Restoranko.Domains.Restaurants.Domain.Models;
using Restoranko.Domains.Suppliers.Domain.Models;
using Restoranko.Infrastructure.InfrastructureDomains.Email;
using Restoranko.Infrastructure.InfrastructureDomains.Sms;
using Restoranko.Infrastructure.Persistence;
using Restoranko.Shared;

namespace Restoranko.Domains.Messaging.Domain.Services;

public sealed class MessagingService(
    IRepository<SalesRepresentative> salesRepresentativeRepository,
    IRepository<OutboundMessage> outboundMessageRepository,
    IEmailSendingService emailSendingService,
    ISmsSendingService smsSendingService) : IMessagingService
{
    private const string UnresolvedAddress = "UNKNOWN";

    public async Task SendOrderMessages(Restaurant restaurant, string? creatorPhoneNumber, IReadOnlyCollection<SupplierOrder> supplierOrders)
    {
        foreach (var supplierOrder in supplierOrders)
        {
            var salesRepresentative = await salesRepresentativeRepository.GetById(supplierOrder.SalesRepresentativeId);
            if (salesRepresentative is null)
            {
                var unresolvedMessage = OrderMessage.CreateOrderMessage(restaurant, supplierOrder, creatorPhoneNumber, supplierOrder.Channel, UnresolvedAddress);
                unresolvedMessage.MarkFailed(MessagingErrors.SalesRepresentativeNotFound.Message);
                supplierOrder.MarkSendFailed();
                await outboundMessageRepository.Add(unresolvedMessage);

                continue;
            }

            OrderMessage orderMessage;
            Result sendResult;

            if (supplierOrder.Channel == Channel.Email)
            {
                if (string.IsNullOrWhiteSpace(salesRepresentative.Email))
                {
                    var missingEmailMessage = OrderMessage.CreateOrderMessage(restaurant, supplierOrder, creatorPhoneNumber, supplierOrder.Channel, UnresolvedAddress);
                    missingEmailMessage.MarkFailed(MessagingErrors.SalesRepresentativeMissingEmail.Message);
                    supplierOrder.MarkSendFailed();
                    await outboundMessageRepository.Add(missingEmailMessage);

                    continue;
                }

                var emailAddress = salesRepresentative.Email;
                orderMessage = OrderMessage.CreateOrderMessage(restaurant, supplierOrder, creatorPhoneNumber, supplierOrder.Channel, emailAddress);

                sendResult = await emailSendingService.SendAsync(emailAddress, restaurant.Name, $"Porudzbina - {restaurant.Name}", orderMessage.Body);
            }
            else
            {
                var phoneNumber = salesRepresentative.PhoneNumber;
                orderMessage = OrderMessage.CreateOrderMessage(restaurant, supplierOrder, creatorPhoneNumber, supplierOrder.Channel, phoneNumber);

                sendResult = await smsSendingService.SendAsync(phoneNumber, orderMessage.Body);
            }

            if (sendResult.IsSuccess)
            {
                orderMessage.MarkSent(string.Empty);
                supplierOrder.MarkSent();
            }
            else
            {
                orderMessage.MarkFailed(sendResult.Error.Message);
                supplierOrder.MarkSendFailed();
            }

            await outboundMessageRepository.Add(orderMessage);
        }

        await outboundMessageRepository.SaveChanges();
    }
}
