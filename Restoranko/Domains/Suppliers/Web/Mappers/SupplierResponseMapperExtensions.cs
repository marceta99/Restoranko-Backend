using Restoranko.Domains.Messaging.Domain.DomainModelDtos;
using Restoranko.Domains.Suppliers.Domain.DomainModelDtos;
using Restoranko.Domains.Suppliers.Domain.Models;
using Restoranko.Domains.Suppliers.Web.WebDtos;

namespace Restoranko.Domains.Suppliers.Web.Mappers;

public static class SupplierResponseMapperExtensions
{
    public static PriceReminderResponseWebDto ToPriceReminderResponseWebDto(this PriceReminderModelDto priceReminderModelDto) =>
        new(
            priceReminderModelDto.Id,
            priceReminderModelDto.SalesRepresentativeFullName,
            priceReminderModelDto.Channel,
            priceReminderModelDto.ToAddress,
            priceReminderModelDto.Status,
            priceReminderModelDto.Error,
            priceReminderModelDto.CreatedAt,
            priceReminderModelDto.SentAt);

    public static PriceReminderScheduleWebDto ToPriceReminderScheduleWebDto(this PriceReminderSchedule schedule) =>
        new(schedule.RemindersEnabled, schedule.Frequency, schedule.DayOfWeek, schedule.DayOfMonth, schedule.TimeOfDay);

    public static SupplierResponseWebDto ToSupplierResponseWebDto(this SupplierModelDto supplierModelDto) =>
        new(
            supplierModelDto.Id,
            supplierModelDto.CompanyName,
            supplierModelDto.Category,
            supplierModelDto.IsAllDay,
            supplierModelDto.OrderCutoffTime,
            supplierModelDto.PriceReminderSchedule.ToPriceReminderScheduleWebDto(),
            supplierModelDto.ProductsCount,
            supplierModelDto.RepresentativesCount,
            supplierModelDto.PrimaryRepresentative is null
                ? null
                : new PrimaryRepresentativeResponseWebDto(
                    supplierModelDto.PrimaryRepresentative.FullName, supplierModelDto.PrimaryRepresentative.Email));

    public static CreatedSupplierResponseWebDto ToCreatedSupplierResponseWebDto(this CreatedSupplierModelDto createdSupplierModelDto) =>
        new(
            createdSupplierModelDto.Supplier.ToSupplierResponseWebDto(),
            createdSupplierModelDto.Representatives.Select(representative => representative.ToSalesRepresentativeResponseWebDto()).ToList());

    public static SalesRepresentativeResponseWebDto ToSalesRepresentativeResponseWebDto(this SalesRepresentativeModelDto salesRepresentativeModelDto) =>
        new(
            salesRepresentativeModelDto.Id,
            salesRepresentativeModelDto.SupplierId,
            salesRepresentativeModelDto.FullName,
            salesRepresentativeModelDto.PhoneNumber,
            salesRepresentativeModelDto.Email,
            salesRepresentativeModelDto.PreferredChannel);

    public static RestaurantRepresentativeResponseWebDto ToRestaurantRepresentativeResponseWebDto(this RestaurantRepresentativeModelDto restaurantRepresentativeModelDto) =>
        new(
            restaurantRepresentativeModelDto.RestaurantId,
            restaurantRepresentativeModelDto.RestaurantName,
            restaurantRepresentativeModelDto.SalesRepresentativeId,
            restaurantRepresentativeModelDto.SalesRepresentativeFullName);
}
