using Restoranko.Domains.Suppliers.Domain.DomainModelDtos;
using Restoranko.Domains.Suppliers.Domain.Models;

namespace Restoranko.Domains.Suppliers.Domain.Mappers;

public static class SupplierDomainModelMapper
{
    public static SupplierModelDto ToSupplierModelDto(this Supplier supplier) =>
        new(supplier.Id, supplier.CompanyName, supplier.Category, supplier.IsAllDay, supplier.OrderCutoffTime, supplier.PriceReminderSchedule);

    public static SalesRepresentativeModelDto ToSalesRepresentativeModelDto(this SalesRepresentative salesRepresentative) =>
        new(
            salesRepresentative.Id,
            salesRepresentative.SupplierId,
            salesRepresentative.FullName,
            salesRepresentative.PhoneNumber,
            salesRepresentative.Email,
            salesRepresentative.PreferredChannel);
}
