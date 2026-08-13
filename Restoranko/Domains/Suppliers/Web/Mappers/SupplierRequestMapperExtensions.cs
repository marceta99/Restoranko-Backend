using Restoranko.Domains.Suppliers.Domain.DomainModelDtos;
using Restoranko.Domains.Suppliers.Domain.Models;
using Restoranko.Domains.Suppliers.Web.WebDtos;

namespace Restoranko.Domains.Suppliers.Web.Mappers;

public static class SupplierRequestMapperExtensions
{
    public static PriceReminderSchedule ToPriceReminderSchedule(this PriceReminderScheduleWebDto scheduleWebDto) =>
        new(scheduleWebDto.RemindersEnabled, scheduleWebDto.Frequency, scheduleWebDto.DayOfWeek, scheduleWebDto.DayOfMonth, scheduleWebDto.TimeOfDay);

    public static CreateSupplierModelDto ToCreateSupplierModelDto(this CreateSupplierRequestWebDto request) =>
        new(
            request.CompanyName,
            request.Category,
            request.IsAllDay,
            request.OrderCutoffTime,
            request.PriceReminderSchedule.ToPriceReminderSchedule(),
            request.Representatives.Select(representative => representative.ToCreateSalesRepresentativeModelDto()).ToList());

    public static UpdateSupplierModelDto ToUpdateSupplierModelDto(this UpdateSupplierRequestWebDto request) =>
        new(request.CompanyName, request.Category, request.IsAllDay, request.OrderCutoffTime, request.PriceReminderSchedule.ToPriceReminderSchedule());

    public static CreateSalesRepresentativeModelDto ToCreateSalesRepresentativeModelDto(this CreateSalesRepresentativeRequestWebDto request) =>
        new(request.FullName, request.PhoneNumber, request.Email, request.PreferredChannel);

    public static UpdateSalesRepresentativeModelDto ToUpdateSalesRepresentativeModelDto(this UpdateSalesRepresentativeRequestWebDto request) =>
        new(request.FullName, request.PhoneNumber, request.Email, request.PreferredChannel);
}
