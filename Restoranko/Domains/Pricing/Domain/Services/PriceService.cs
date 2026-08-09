using Restoranko.Domains.Pricing.Domain.DomainModelDtos;
using Restoranko.Domains.Pricing.Domain.Mappers;
using Restoranko.Domains.Pricing.Domain.Models;
using Restoranko.Domains.Pricing.Ports.Input;
using Restoranko.Domains.SupplierProducts.Ports.Output;
using Restoranko.Domains.Suppliers.Domain.Models;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Infrastructure.Persistence;
using Restoranko.Shared;

namespace Restoranko.Domains.Pricing.Domain.Services;

public sealed class PriceService(
    IRepository<RestaurantUser> restaurantUserRepository,
    IRepository<Supplier> supplierRepository,
    ISupplierProductRepository supplierProductRepository,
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

        var supplierProduct = await supplierProductRepository.GetFirstWhere(supplierProduct =>
            supplierProduct.SupplierId == supplierId && supplierProduct.ProductId == productId);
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

        var supplierProduct = await supplierProductRepository.GetFirstWhere(supplierProduct =>
            supplierProduct.SupplierId == supplierId && supplierProduct.ProductId == productId);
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

    public async Task<Result<SupplierPriceProfileModelDto>> ResolveByToken(Guid token)
    {
        var supplier = await supplierRepository.GetFirstWhere(supplier => supplier.PriceUpdateToken == token);
        if (supplier is null)
        {
            return PricingErrors.InvalidPriceToken;
        }

        var supplierProducts = await supplierProductRepository.GetSupplierProducts(supplierProduct => supplierProduct.SupplierId == supplier.Id);

        return supplier.ToSupplierPriceProfileModelDto(supplierProducts);
    }

    public async Task<Result<PriceChangeModelDto>> UpdatePriceByToken(Guid token, Guid productId, decimal newPrice)
    {
        var supplier = await supplierRepository.GetFirstWhere(supplier => supplier.PriceUpdateToken == token);
        if (supplier is null)
        {
            return PricingErrors.InvalidPriceToken;
        }

        var supplierProduct = await supplierProductRepository.GetFirstWhere(supplierProduct =>
            supplierProduct.SupplierId == supplier.Id && supplierProduct.ProductId == productId);
        if (supplierProduct is null)
        {
            return PricingErrors.SupplierProductNotFound;
        }

        var oldPrice = supplierProduct.CurrentPrice;
        supplierProduct.SetPrice(newPrice);
        supplierProductRepository.Update(supplierProduct);

        var priceChange = new PriceChange(supplierProduct.Id, oldPrice, newPrice, PriceChangeSource.Supplier);
        await priceChangeRepository.Add(priceChange);
        await priceChangeRepository.SaveChanges();

        return priceChange.ToPriceChangeModelDto();
    }

    public async Task<Result<Guid>> RegenerateToken(Guid userId, Guid supplierId)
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

        supplier.RegenerateToken();
        await supplierRepository.SaveChanges();

        return supplier.PriceUpdateToken;
    }
}
