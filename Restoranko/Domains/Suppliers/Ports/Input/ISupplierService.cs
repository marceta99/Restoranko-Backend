using Restoranko.Domains.Suppliers.Domain.Models;
using Restoranko.Domains.Suppliers.Dtos;
using Restoranko.Shared;

namespace Restoranko.Domains.Suppliers.Ports.Input;

public interface ISupplierService
{
    Task<Result<SupplierResponseDto>> CreateSupplier(
        Guid userId,
        string companyName,
        SupplierCategory category,
        bool isAllDay,
        TimeOnly? orderCutoffTime,
        PriceReminderSchedule priceReminderSchedule);

    Task<Result<IReadOnlyList<SupplierResponseDto>>> ListSuppliers(Guid userId);

    Task<Result<SupplierResponseDto>> GetSupplierDetails(Guid userId, Guid supplierId);

    Task<Result<SupplierResponseDto>> UpdateSupplier(
        Guid userId,
        Guid supplierId,
        string companyName,
        SupplierCategory category,
        bool isAllDay,
        TimeOnly? orderCutoffTime,
        PriceReminderSchedule priceReminderSchedule);
}
