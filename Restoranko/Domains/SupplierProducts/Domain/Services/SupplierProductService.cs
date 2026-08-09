using Restoranko.Domains.Products.Domain.Models;
using Restoranko.Domains.SupplierProducts.Domain.DomainModelDtos;
using Restoranko.Domains.SupplierProducts.Domain.Mappers;
using Restoranko.Domains.SupplierProducts.Domain.Models;
using Restoranko.Domains.SupplierProducts.Ports.Input;
using Restoranko.Domains.SupplierProducts.Ports.Output;
using Restoranko.Domains.Suppliers.Domain.Models;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Infrastructure.Persistence;
using Restoranko.Shared;

namespace Restoranko.Domains.SupplierProducts.Domain.Services;

public sealed class SupplierProductService(
    IRepository<RestaurantUser> restaurantUserRepository,
    IRepository<Product> productRepository,
    IRepository<Supplier> supplierRepository,
    ISupplierProductRepository supplierProductRepository) : ISupplierProductService
{
    public async Task<Result> LinkSupplierProduct(Guid userId, Guid productId, Guid supplierId)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return SupplierProductErrors.RestaurantUserNotFound;
        }

        var product = await productRepository.GetById(productId);
        if (product is null || product.ChainId != restaurantUser.ChainId)
        {
            return SupplierProductErrors.ProductNotFound;
        }

        var supplier = await supplierRepository.GetById(supplierId);
        if (supplier is null || supplier.ChainId != restaurantUser.ChainId)
        {
            return SupplierProductErrors.SupplierNotFound;
        }

        var alreadyLinked = await supplierProductRepository.Any(supplierProduct =>
            supplierProduct.SupplierId == supplierId && supplierProduct.ProductId == productId);
        if (alreadyLinked)
        {
            return SupplierProductErrors.SupplierProductAlreadyLinked;
        }

        var link = new SupplierProduct(supplierId, productId);
        await supplierProductRepository.Add(link);
        await supplierProductRepository.SaveChanges();

        return Result.Success();
    }

    public async Task<Result<IReadOnlyList<SupplierOfferModelDto>>> ListSuppliersOffersForProduct(Guid userId, Guid productId)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return SupplierProductErrors.RestaurantUserNotFound;
        }

        var product = await productRepository.GetById(productId);
        if (product is null || product.ChainId != restaurantUser.ChainId)
        {
            return SupplierProductErrors.ProductNotFound;
        }

        var supplierProducts = await supplierProductRepository.GetSupplierProducts(supplierProduct => supplierProduct.ProductId == productId);

        return supplierProducts.ToSupplierOfferModelDtos();
    }

    public async Task<Result<IReadOnlyList<ProductOfferModelDto>>> ListProductsForSupplier(Guid userId, Guid supplierId)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return SupplierProductErrors.RestaurantUserNotFound;
        }

        var supplier = await supplierRepository.GetById(supplierId);
        if (supplier is null || supplier.ChainId != restaurantUser.ChainId)
        {
            return SupplierProductErrors.SupplierNotFound;
        }

        var supplierProducts = await supplierProductRepository.GetSupplierProducts(supplierProduct => supplierProduct.SupplierId == supplierId);

        return supplierProducts.ToProductOfferModelDtos();
    }
}
