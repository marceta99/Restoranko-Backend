using Microsoft.Extensions.Options;
using Restoranko.Domains.Messaging.Domain.DomainModelDtos;
using Restoranko.Domains.Messaging.Domain.Errors;
using Restoranko.Domains.Messaging.Domain.Models;
using Restoranko.Domains.Messaging.Ports.Input;
using Restoranko.Domains.Messaging.Ports.Output;
using Restoranko.Domains.Ordering.Domain.Models;
using Restoranko.Domains.Restaurants.Domain.Models;
using Restoranko.Domains.Suppliers.Domain.Models;
using Restoranko.Infrastructure.InfrastructureDomains.Email;
using Restoranko.Infrastructure.InfrastructureDomains.Sms;
using Restoranko.Infrastructure.Persistence;
using Restoranko.Infrastructure.Settings;
using Restoranko.Shared;

namespace Restoranko.Domains.Messaging.Domain.Services;

public sealed class MessagingService(
    IRepository<SalesRepresentative> salesRepresentativeRepository,
    IRepository<Supplier> supplierRepository,
    IRepository<RestaurantSupplierRepresentativeAssignment> representativeAssignmentRepository,
    IRepository<OutboundMessage> outboundMessageRepository,
    IPriceReminderMessageRepository priceReminderMessageRepository,
    IEmailSendingService emailSendingService,
    ISmsSendingService smsSendingService,
    IOptions<ClientSettings> clientSettings) : IMessagingService
{
    private const string UnresolvedAddress = "UNKNOWN";

    private readonly ClientSettings _clientSettings = clientSettings.Value;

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

    public async Task SendPriceReminders(Guid supplierId)
    {
        var supplier = await supplierRepository.GetById(supplierId);
        if (supplier is null)
        {
            return;
        }

        var assignments = await representativeAssignmentRepository.GetAllWhere(assignment => assignment.SupplierId == supplierId);

        var distinctSalesRepresentativeIds = assignments
            .Select(assignment => assignment.SalesRepresentativeId)
            .Distinct();

        var magicLinkUrl = $"{_clientSettings.BaseUrl}/price-updates/{supplier.PriceUpdateToken}";

        foreach (var salesRepresentativeId in distinctSalesRepresentativeIds)
        {
            var salesRepresentative = await salesRepresentativeRepository.GetById(salesRepresentativeId);
            if (salesRepresentative is null)
            {
                var unresolvedMessage = PriceReminderMessage.CreatePriceReminderMessage(
                    supplier, salesRepresentativeId, magicLinkUrl, Channel.Sms, UnresolvedAddress);
                unresolvedMessage.MarkFailed(MessagingErrors.SalesRepresentativeNotFound.Message);
                await outboundMessageRepository.Add(unresolvedMessage);

                continue;
            }

            PriceReminderMessage reminderMessage;
            Result sendResult;

            if (salesRepresentative.PreferredChannel == Channel.Email)
            {
                if (string.IsNullOrWhiteSpace(salesRepresentative.Email))
                {
                    var missingEmailMessage = PriceReminderMessage.CreatePriceReminderMessage(
                        supplier, salesRepresentative.Id, magicLinkUrl, Channel.Email, UnresolvedAddress);
                    missingEmailMessage.MarkFailed(MessagingErrors.SalesRepresentativeMissingEmail.Message);
                    await outboundMessageRepository.Add(missingEmailMessage);

                    continue;
                }

                var emailAddress = salesRepresentative.Email;
                reminderMessage = PriceReminderMessage.CreatePriceReminderMessage(
                    supplier, salesRepresentative.Id, magicLinkUrl, Channel.Email, emailAddress);

                sendResult = await emailSendingService.SendAsync(
                    emailAddress, supplier.CompanyName, $"Podsetnik za azuriranje cena - {supplier.CompanyName}", reminderMessage.Body);
            }
            else
            {
                var phoneNumber = salesRepresentative.PhoneNumber;
                reminderMessage = PriceReminderMessage.CreatePriceReminderMessage(
                    supplier, salesRepresentative.Id, magicLinkUrl, Channel.Sms, phoneNumber);

                sendResult = await smsSendingService.SendAsync(phoneNumber, reminderMessage.Body);
            }

            if (sendResult.IsSuccess)
            {
                reminderMessage.MarkSent(string.Empty);
            }
            else
            {
                reminderMessage.MarkFailed(sendResult.Error.Message);
            }

            await outboundMessageRepository.Add(reminderMessage);
        }

        await outboundMessageRepository.SaveChanges();
    }

    public async Task<IReadOnlyList<PriceReminderModelDto>> GetPriceReminderHistory(Guid supplierId)
    {
        var reminders = await priceReminderMessageRepository.GetAllPriceRemindersWithSalesRepresentative(supplierId);

        return reminders
            .OrderByDescending(reminder => reminder.CreatedAt)
            .Select(reminder => new PriceReminderModelDto(
                reminder.Id,
                reminder.RelatedSalesRepresentative.FullName,
                reminder.Channel,
                reminder.ToAddress,
                reminder.Status,
                reminder.Error,
                reminder.CreatedAt,
                reminder.SentAt))
            .ToList();
    }
}
