using Restoranko.Domains.Suppliers.Domain.Models;
using Restoranko.Domains.Suppliers.Dtos;
using Restoranko.Domains.Suppliers.Mappers;
using Restoranko.Domains.Suppliers.Ports.Input;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Infrastructure.Persistence;
using Restoranko.Shared;

namespace Restoranko.Domains.Suppliers.Domain.Services;

public sealed class SupplierService(
    IRepository<Supplier> supplierRepository,
    IRepository<RestaurantUser> restaurantUserRepository) : ISupplierService
{
    public async Task<Result<SupplierResponseDto>> CreateSupplier(
        Guid userId,
        string companyName,
        SupplierCategory category,
        bool isAllDay,
        TimeOnly? orderCutoffTime,
        PriceReminderSchedule priceReminderSchedule)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return SupplierErrors.CallerHasNoChain;
        }

        var supplier = new Supplier(restaurantUser.ChainId, companyName, category, isAllDay, orderCutoffTime, priceReminderSchedule);
        var createdSupplier = await supplierRepository.AddAndReturn(supplier);
        await supplierRepository.SaveChanges();

        return createdSupplier.ToSupplierResponseDto();
    }
}
