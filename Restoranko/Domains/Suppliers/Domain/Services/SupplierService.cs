using Restoranko.Domains.Messaging.Domain.DomainModelDtos;
using Restoranko.Domains.Messaging.Ports.Input;
using Restoranko.Domains.Restaurants.Domain.Models;
using Restoranko.Domains.Suppliers.Domain.DomainModelDtos;
using Restoranko.Domains.Suppliers.Domain.Mappers;
using Restoranko.Domains.Suppliers.Domain.Models;
using Restoranko.Domains.Suppliers.Ports.Input;
using Restoranko.Domains.SupplierProducts.Domain.Models;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Infrastructure.InfrastructureDomains.BackgroundJobs;
using Restoranko.Infrastructure.Persistence;
using Restoranko.Shared;

namespace Restoranko.Domains.Suppliers.Domain.Services;

public sealed class SupplierService(
    IRepository<Supplier> supplierRepository,
    IRepository<RestaurantUser> restaurantUserRepository,
    IRepository<SalesRepresentative> salesRepresentativeRepository,
    IRepository<Restaurant> restaurantRepository,
    IRepository<RestaurantSupplierRepresentativeAssignment> assignmentRepository,
    IRepository<SupplierProduct> supplierProductRepository,
    IBackgroundJobService backgroundJobService,
    IMessagingService messagingService) : ISupplierService
{
    public async Task<Result<CreatedSupplierModelDto>> CreateSupplier(Guid userId, CreateSupplierModelDto newSupplier)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return SupplierErrors.RestaurantUserNotFound;
        }

        if (newSupplier.Representatives.Count == 0)
        {
            return SupplierErrors.RepresentativeRequired;
        }

        var representativeMissingEmail = newSupplier.Representatives.Any(representative =>
            representative.PreferredChannel == Channel.Email && string.IsNullOrWhiteSpace(representative.Email));
        if (representativeMissingEmail)
        {
            return SupplierErrors.EmailRequiredForEmailChannel;
        }

        var supplier = new Supplier(
            restaurantUser.ChainId, newSupplier.CompanyName, newSupplier.Category, newSupplier.IsAllDay, newSupplier.OrderCutoffTime, newSupplier.PriceReminderSchedule);
        var createdSupplier = await supplierRepository.AddAndReturn(supplier);

        var representatives = newSupplier.Representatives
            .Select(representative => new SalesRepresentative(
                createdSupplier.Id, representative.FullName, representative.PhoneNumber, representative.PreferredChannel, representative.Email))
            .ToList();
        await salesRepresentativeRepository.AddRange(representatives);

        await supplierRepository.SaveChanges();

        SyncPriceReminderJob(createdSupplier);

        return new CreatedSupplierModelDto(
            await BuildSupplierModelDto(createdSupplier),
            representatives.Select(representative => representative.ToSalesRepresentativeModelDto()).ToList());
    }

    public async Task<Result<IReadOnlyList<SupplierModelDto>>> ListSuppliers(
        Guid userId, string? search, SupplierCategory? category, bool? remindersEnabled)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return SupplierErrors.RestaurantUserNotFound;
        }

        var hasSearch = !string.IsNullOrWhiteSpace(search);

        var suppliers = await supplierRepository.GetAllWhere(supplier =>
            supplier.ChainId == restaurantUser.ChainId
            && (!hasSearch || supplier.CompanyName.Contains(search!))
            && (category == null || supplier.Category == category)
            && (remindersEnabled == null || supplier.PriceReminderSchedule.RemindersEnabled == remindersEnabled));

        var supplierModelList = new List<SupplierModelDto>();
        foreach (var supplier in suppliers)
        {
            supplierModelList.Add(await BuildSupplierModelDto(supplier));
        }

        return supplierModelList;
    }

    public async Task<Result<SupplierModelDto>> GetSupplierDetails(Guid userId, Guid supplierId)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return SupplierErrors.RestaurantUserNotFound;
        }

        var supplier = await supplierRepository.GetById(supplierId);
        if (supplier is null || supplier.ChainId != restaurantUser.ChainId)
        {
            return SupplierErrors.SupplierNotFound;
        }

        return await BuildSupplierModelDto(supplier);
    }

    public async Task<Result<SupplierModelDto>> UpdateSupplier(Guid userId, Guid supplierId, UpdateSupplierModelDto request)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return SupplierErrors.RestaurantUserNotFound;
        }

        var supplier = await supplierRepository.GetById(supplierId);
        if (supplier is null || supplier.ChainId != restaurantUser.ChainId)
        {
            return SupplierErrors.SupplierNotFound;
        }

        supplier.UpdateDetails(request.CompanyName, request.Category, request.IsAllDay, request.OrderCutoffTime, request.PriceReminderSchedule);
        await supplierRepository.SaveChanges();

        SyncPriceReminderJob(supplier);

        return await BuildSupplierModelDto(supplier);
    }

    public async Task<Result<SalesRepresentativeModelDto>> CreateSalesRepresentative(Guid userId, Guid supplierId, CreateSalesRepresentativeModelDto newSalesRepresentative)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return SupplierErrors.RestaurantUserNotFound;
        }

        var supplier = await supplierRepository.GetById(supplierId);
        if (supplier is null || supplier.ChainId != restaurantUser.ChainId)
        {
            return SupplierErrors.SupplierNotFound;
        }

        if (newSalesRepresentative.PreferredChannel == Channel.Email && string.IsNullOrWhiteSpace(newSalesRepresentative.Email))
        {
            return SupplierErrors.EmailRequiredForEmailChannel;
        }

        var salesRepresentative = new SalesRepresentative(supplierId, newSalesRepresentative.FullName, newSalesRepresentative.PhoneNumber, newSalesRepresentative.PreferredChannel, newSalesRepresentative.Email);
        var createdSalesRepresentative = await salesRepresentativeRepository.AddAndReturn(salesRepresentative);
        await salesRepresentativeRepository.SaveChanges();

        return createdSalesRepresentative.ToSalesRepresentativeModelDto();
    }

    public async Task<Result<IReadOnlyList<SalesRepresentativeModelDto>>> ListSalesRepresentatives(Guid userId, Guid supplierId)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return SupplierErrors.RestaurantUserNotFound;
        }

        var supplier = await supplierRepository.GetById(supplierId);
        if (supplier is null || supplier.ChainId != restaurantUser.ChainId)
        {
            return SupplierErrors.SupplierNotFound;
        }

        var salesRepresentatives = await salesRepresentativeRepository.GetAllWhere(salesRepresentative => salesRepresentative.SupplierId == supplierId);

        return salesRepresentatives.Select(salesRepresentative => salesRepresentative.ToSalesRepresentativeModelDto()).ToList();
    }

    public async Task<Result<SalesRepresentativeModelDto>> UpdateSalesRepresentative(
        Guid userId, Guid supplierId, Guid salesRepresentativeId, UpdateSalesRepresentativeModelDto updatedSalesRepresentative)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return SupplierErrors.RestaurantUserNotFound;
        }

        var supplier = await supplierRepository.GetById(supplierId);
        if (supplier is null || supplier.ChainId != restaurantUser.ChainId)
        {
            return SupplierErrors.SupplierNotFound;
        }

        var salesRepresentative = await salesRepresentativeRepository.GetById(salesRepresentativeId);
        if (salesRepresentative is null || salesRepresentative.SupplierId != supplierId)
        {
            return SupplierErrors.SalesRepresentativeNotFound;
        }

        var detailsUpdated = salesRepresentative.UpdateDetails(
            updatedSalesRepresentative.FullName,
            updatedSalesRepresentative.PhoneNumber,
            updatedSalesRepresentative.Email,
            updatedSalesRepresentative.PreferredChannel);
        if (!detailsUpdated.IsSuccess)
        {
            return detailsUpdated.Error;
        }

        await salesRepresentativeRepository.SaveChanges();

        return salesRepresentative.ToSalesRepresentativeModelDto();
    }

    public async Task<Result> SetRestaurantRepresentative(Guid userId, Guid supplierId, Guid restaurantId, Guid salesRepresentativeId)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return SupplierErrors.RestaurantUserNotFound;
        }

        var supplier = await supplierRepository.GetById(supplierId);
        if (supplier is null || supplier.ChainId != restaurantUser.ChainId)
        {
            return SupplierErrors.SupplierNotFound;
        }

        var restaurant = await restaurantRepository.GetById(restaurantId);
        if (restaurant is null || restaurant.ChainId != restaurantUser.ChainId)
        {
            return SupplierErrors.RestaurantNotFound;
        }

        var salesRepresentative = await salesRepresentativeRepository.GetById(salesRepresentativeId);
        if (salesRepresentative is null || salesRepresentative.SupplierId != supplierId)
        {
            return SupplierErrors.SalesRepresentativeNotFound;
        }

        var existingAssignment = await assignmentRepository.GetFirstWhere(assignment =>
            assignment.SupplierId == supplierId && assignment.RestaurantId == restaurantId);

        if (existingAssignment is not null)
        {
            if (existingAssignment.SalesRepresentativeId == salesRepresentativeId)
            {
                return SupplierErrors.RepresentativeAlreadyAssignedToRestaurant;
            }

            existingAssignment.ReassignRepresentative(salesRepresentativeId);
        }
        else
        {
            var assignment = new RestaurantSupplierRepresentativeAssignment(supplierId, restaurantId, salesRepresentativeId);
            await assignmentRepository.Add(assignment);
        }

        await assignmentRepository.SaveChanges();

        return Result.Success();
    }

    public async Task<Result<IReadOnlyList<RestaurantRepresentativeModelDto>>> ListRestaurantRepresentatives(Guid userId, Guid supplierId)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return SupplierErrors.RestaurantUserNotFound;
        }

        var supplier = await supplierRepository.GetById(supplierId);
        if (supplier is null || supplier.ChainId != restaurantUser.ChainId)
        {
            return SupplierErrors.SupplierNotFound;
        }

        var restaurants = await restaurantRepository.GetAllWhere(restaurant => restaurant.ChainId == restaurantUser.ChainId);
        var assignments = await assignmentRepository.GetAllWhere(assignment => assignment.SupplierId == supplierId);
        var salesRepresentatives = await salesRepresentativeRepository.GetAllWhere(salesRepresentative => salesRepresentative.SupplierId == supplierId);

        return restaurants.ToRestaurantRepresentativeModelDtos(assignments, salesRepresentatives);
    }

    public async Task<Result<SupplierModelDto>> ToggleReminders(Guid userId, Guid supplierId, bool remindersEnabled)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return SupplierErrors.RestaurantUserNotFound;
        }

        var supplier = await supplierRepository.GetById(supplierId);
        if (supplier is null || supplier.ChainId != restaurantUser.ChainId)
        {
            return SupplierErrors.SupplierNotFound;
        }

        supplier.SetRemindersEnabled(remindersEnabled);
        await supplierRepository.SaveChanges();

        SyncPriceReminderJob(supplier);

        return await BuildSupplierModelDto(supplier);
    }

    public async Task<Result<SalesRepresentativeModelDto>> SetPreferredChannel(Guid userId, Guid supplierId, Guid salesRepresentativeId, Channel preferredChannel)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return SupplierErrors.RestaurantUserNotFound;
        }

        var supplier = await supplierRepository.GetById(supplierId);
        if (supplier is null || supplier.ChainId != restaurantUser.ChainId)
        {
            return SupplierErrors.SupplierNotFound;
        }

        var salesRepresentative = await salesRepresentativeRepository.GetById(salesRepresentativeId);
        if (salesRepresentative is null || salesRepresentative.SupplierId != supplierId)
        {
            return SupplierErrors.SalesRepresentativeNotFound;
        }

        var channelSet = salesRepresentative.SetPreferredChannel(preferredChannel);
        if (!channelSet.IsSuccess)
        {
            return channelSet.Error;
        }

        await salesRepresentativeRepository.SaveChanges();

        return salesRepresentative.ToSalesRepresentativeModelDto();
    }

    public async Task<Result> SendPriceReminderNow(Guid userId, Guid supplierId)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return SupplierErrors.RestaurantUserNotFound;
        }

        var supplier = await supplierRepository.GetById(supplierId);
        if (supplier is null || supplier.ChainId != restaurantUser.ChainId)
        {
            return SupplierErrors.SupplierNotFound;
        }

        await messagingService.SendPriceReminders(supplierId);

        return Result.Success();
    }

    public async Task<Result<IReadOnlyList<PriceReminderModelDto>>> GetPriceReminderHistory(Guid userId, Guid supplierId)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return SupplierErrors.RestaurantUserNotFound;
        }

        var supplier = await supplierRepository.GetById(supplierId);
        if (supplier is null || supplier.ChainId != restaurantUser.ChainId)
        {
            return SupplierErrors.SupplierNotFound;
        }

        var history = await messagingService.GetPriceReminderHistory(supplierId);

        return Result<IReadOnlyList<PriceReminderModelDto>>.Success(history);
    }

    private void SyncPriceReminderJob(Supplier supplier)
    {
        if (supplier.PriceReminderSchedule.RemindersEnabled)
        {
            backgroundJobService.ScheduleOrUpdatePriceReminder(supplier.Id, supplier.PriceReminderSchedule.ToCronExpression());
        }
        else
        {
            backgroundJobService.RemovePriceReminder(supplier.Id);
        }
    }

    private async Task<SupplierModelDto> BuildSupplierModelDto(Supplier supplier)
    {
        var productsCount = (await supplierProductRepository.GetAllWhere(supplierProduct => supplierProduct.SupplierId == supplier.Id)).Count;

        var representatives = await salesRepresentativeRepository.GetAllWhere(representative => representative.SupplierId == supplier.Id);
        var firstRepresentative = representatives.OrderBy(representative => representative.Id).FirstOrDefault();
        var primaryRepresentative = firstRepresentative is null
            ? null
            : new PrimaryRepresentativeModelDto(firstRepresentative.FullName, firstRepresentative.Email);

        return supplier.ToSupplierModelDto(productsCount, representatives.Count, primaryRepresentative);
    }
}
