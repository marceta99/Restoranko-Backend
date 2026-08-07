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

    public async Task<Result<IReadOnlyList<SupplierResponseDto>>> ListSuppliers(Guid userId)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return SupplierErrors.CallerHasNoChain;
        }

        var suppliers = await supplierRepository.GetAllWhere(supplier => supplier.ChainId == restaurantUser.ChainId);

        return suppliers.Select(supplier => supplier.ToSupplierResponseDto()).ToList();
    }

    public async Task<Result<SupplierResponseDto>> GetSupplierDetails(Guid userId, Guid supplierId)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return SupplierErrors.CallerHasNoChain;
        }

        var supplier = await supplierRepository.GetById(supplierId);
        if (supplier is null || supplier.ChainId != restaurantUser.ChainId)
        {
            return SupplierErrors.SupplierNotFound;
        }

        return supplier.ToSupplierResponseDto();
    }

    public async Task<Result<SupplierResponseDto>> UpdateSupplier(
        Guid userId,
        Guid supplierId,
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

        var supplier = await supplierRepository.GetById(supplierId);
        if (supplier is null || supplier.ChainId != restaurantUser.ChainId)
        {
            return SupplierErrors.SupplierNotFound;
        }

        supplier.UpdateDetails(companyName, category, isAllDay, orderCutoffTime, priceReminderSchedule);
        await supplierRepository.SaveChanges();

        return supplier.ToSupplierResponseDto();
    }
}
