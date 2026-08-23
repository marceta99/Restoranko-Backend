using Restoranko.Domains.Messaging.Domain.DomainModelDtos;
using Restoranko.Domains.Suppliers.Domain.DomainModelDtos;
using Restoranko.Domains.Suppliers.Domain.Models;
using Restoranko.Shared;

namespace Restoranko.Domains.Suppliers.Ports.Input;

public interface ISupplierService
{
    Task<Result<CreatedSupplierModelDto>> CreateSupplier(Guid userId, CreateSupplierModelDto newSupplier);

    Task<Result<IReadOnlyList<SupplierModelDto>>> ListSuppliers(Guid userId, string? search, SupplierCategory? category, bool? remindersEnabled);

    Task<Result<SupplierModelDto>> GetSupplierDetails(Guid userId, Guid supplierId);

    Task<Result<SupplierModelDto>> UpdateSupplier(Guid userId, Guid supplierId, UpdateSupplierModelDto request);

    Task<Result<SalesRepresentativeModelDto>> CreateSalesRepresentative(Guid userId, Guid supplierId, CreateSalesRepresentativeModelDto newSalesRepresentative);

    Task<Result<IReadOnlyList<SalesRepresentativeModelDto>>> ListSalesRepresentatives(Guid userId, Guid supplierId);

    Task<Result<SalesRepresentativeModelDto>> UpdateSalesRepresentative(
        Guid userId, Guid supplierId, Guid salesRepresentativeId, UpdateSalesRepresentativeModelDto updatedSalesRepresentative);

    Task<Result> SetRestaurantRepresentative(Guid userId, Guid supplierId, Guid restaurantId, Guid salesRepresentativeId);

    Task<Result<IReadOnlyList<RestaurantRepresentativeModelDto>>> ListRestaurantRepresentatives(Guid userId, Guid supplierId);

    Task<Result<SupplierModelDto>> ToggleReminders(Guid userId, Guid supplierId, bool remindersEnabled);

    Task<Result<SalesRepresentativeModelDto>> SetPreferredChannel(Guid userId, Guid supplierId, Guid salesRepresentativeId, Channel preferredChannel);

    Task<Result> SendPriceReminderNow(Guid userId, Guid supplierId);

    Task<Result<IReadOnlyList<PriceReminderModelDto>>> GetPriceReminderHistory(Guid userId, Guid supplierId);
}
