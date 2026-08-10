using Restoranko.Domains.Managers.Domain.Models;
using Restoranko.Domains.Ordering.Domain.DomainModelDtos;
using Restoranko.Domains.Ordering.Domain.Mappers;
using Restoranko.Domains.Ordering.Ports.Input;
using Restoranko.Domains.Products.Domain.Models;
using Restoranko.Domains.SupplierProducts.Domain.Models;
using Restoranko.Domains.SupplierProducts.Ports.Output;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Infrastructure.Persistence;
using Restoranko.Shared;

namespace Restoranko.Domains.Ordering.Domain.Services;

public sealed class OrderService(
    IRepository<RestaurantUser> restaurantUserRepository,
    ISupplierProductRepository supplierProductRepository) : IOrderService
{
    public async Task<Result<IReadOnlyList<OrderableOfferModelDto>>> SearchOffers(Guid userId, string? productName)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return OrderErrors.RestaurantUserNotFound;
        }

        var chainId = restaurantUser.ChainId;
        var categoryFilter = ToCategoryFilter(restaurantUser);

        var supplierProducts = categoryFilter is null
            ? await GetAllOrderableSupplierProducts(chainId)
            : await GetOrderableSupplierProductsForCategory(chainId, categoryFilter.Value);

        if (!string.IsNullOrWhiteSpace(productName))
        {
            supplierProducts = supplierProducts
                .Where(supplierProduct => supplierProduct.Product.Name.Contains(productName, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        var currentTime = TimeOnly.FromDateTime(BelgradeTime.Now);

        return supplierProducts.ToOrderableOfferModelDtos(currentTime);
    }

    private Task<IList<SupplierProduct>> GetAllOrderableSupplierProducts(Guid chainId) =>
        supplierProductRepository.GetSupplierProducts(supplierProduct =>
            supplierProduct.Product.ChainId == chainId
            && supplierProduct.CurrentPrice != null);

    private Task<IList<SupplierProduct>> GetOrderableSupplierProductsForCategory(Guid chainId, ProductCategory category) =>
        supplierProductRepository.GetSupplierProducts(supplierProduct =>
            supplierProduct.Product.ChainId == chainId
            && supplierProduct.CurrentPrice != null
            && supplierProduct.Product.Category == category);

    private static ProductCategory? ToCategoryFilter(RestaurantUser restaurantUser) =>
        restaurantUser switch
        {
            RestaurantManager { ManagerType: ManagerType.Food } => ProductCategory.Food,
            RestaurantManager { ManagerType: ManagerType.Drink } => ProductCategory.Drink,
            _ => null,
        };
}
