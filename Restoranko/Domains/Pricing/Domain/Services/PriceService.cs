using Restoranko.Domains.Pricing.Domain.DomainModelDtos;
using Restoranko.Domains.Pricing.Domain.Mappers;
using Restoranko.Domains.Pricing.Domain.Models;
using Restoranko.Domains.Pricing.Ports.Input;
using Restoranko.Domains.Products.Domain.Models;
using Restoranko.Domains.Suppliers.Domain.Models;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Infrastructure.Persistence;
using Restoranko.Shared;

namespace Restoranko.Domains.Pricing.Domain.Services;

public sealed class PriceService(
    IRepository<RestaurantUser> restaurantUserRepository,
    IRepository<Supplier> supplierRepository,
    IRepository<SupplierProduct> supplierProductRepository,
    IRepository<PriceChange> priceChangeRepository) : IPriceService
{
    public async Task<Result<PriceChangeModelDto>> SetPrice(Guid userId, Guid supplierId, Guid productId, decimal newPrice)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return PricingErrors.RestaurantUserNotFound;
        }

        var supplier = await supplierRepository.GetById(supplierId);
        if (supplier is null || supplier.ChainId != restaurantUser.ChainId)
        {
            return PricingErrors.SupplierNotFound;
        }

        var supplierProduct = await supplierProductRepository.GetFirstWhere(sp =>
            sp.SupplierId == supplierId && sp.ProductId == productId);
        if (supplierProduct is null)
        {
            return PricingErrors.SupplierProductNotFound;
        }

        var oldPrice = supplierProduct.CurrentPrice;
        supplierProduct.SetPrice(newPrice);
        supplierProductRepository.Update(supplierProduct);

        var priceChange = new PriceChange(supplierProduct.Id, oldPrice, newPrice, PriceChangeSource.RestaurantManager, userId);
        await priceChangeRepository.Add(priceChange);
        await priceChangeRepository.SaveChanges();

        return priceChange.ToPriceChangeModelDto();
    }

    public async Task<Result<IReadOnlyList<PriceChangeModelDto>>> GetPriceHistory(Guid userId, Guid supplierId, Guid productId)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return PricingErrors.RestaurantUserNotFound;
        }

        var supplier = await supplierRepository.GetById(supplierId);
        if (supplier is null || supplier.ChainId != restaurantUser.ChainId)
        {
            return PricingErrors.SupplierNotFound;
        }

        var supplierProduct = await supplierProductRepository.GetFirstWhere(sp =>
            sp.SupplierId == supplierId && sp.ProductId == productId);
        if (supplierProduct is null)
        {
            return PricingErrors.SupplierProductNotFound;
        }

        var priceChanges = await priceChangeRepository.GetAllWhere(priceChange => priceChange.SupplierProductId == supplierProduct.Id);

        return priceChanges
            .OrderBy(priceChange => priceChange.ChangedAt)
            .Select(priceChange => priceChange.ToPriceChangeModelDto())
            .ToList();
    }
}
