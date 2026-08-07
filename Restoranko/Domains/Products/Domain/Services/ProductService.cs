using Restoranko.Domains.Products.Domain.DomainModelDtos;
using Restoranko.Domains.Products.Domain.Mappers;
using Restoranko.Domains.Products.Domain.Models;
using Restoranko.Domains.Products.Ports.Input;
using Restoranko.Domains.Suppliers.Domain.Models;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Infrastructure.Persistence;
using Restoranko.Shared;

namespace Restoranko.Domains.Products.Domain.Services;

public sealed class ProductService(
    IRepository<Product> productRepository,
    IRepository<RestaurantUser> restaurantUserRepository,
    IRepository<Supplier> supplierRepository,
    IRepository<SupplierProduct> supplierProductRepository) : IProductService
{
    public async Task<Result<ProductModelDto>> CreateProduct(Guid userId, CreateProductModelDto newProduct)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return ProductErrors.RestaurantUserNotFound;
        }

        var nameTaken = await productRepository.Any(product =>
            product.ChainId == restaurantUser.ChainId && product.Name == newProduct.Name);
        if (nameTaken)
        {
            return ProductErrors.ProductNameAlreadyExists;
        }

        var product = new Product(restaurantUser.ChainId, newProduct.Name, newProduct.Category, newProduct.UnitOfMeasure);
        var createdProduct = await productRepository.AddAndReturn(product);
        await productRepository.SaveChanges();

        return createdProduct.ToProductModelDto();
    }

    public async Task<Result<IReadOnlyList<ProductModelDto>>> ListProducts(Guid userId, string? search)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return ProductErrors.RestaurantUserNotFound;
        }

        var products = string.IsNullOrWhiteSpace(search)
            ? await productRepository.GetAllWhere(product => product.ChainId == restaurantUser.ChainId)
            : await productRepository.GetAllWhere(product =>
                product.ChainId == restaurantUser.ChainId && product.Name.Contains(search));

        return products.Select(product => product.ToProductModelDto()).ToList();
    }

    public async Task<Result<ProductModelDto>> UpdateProduct(Guid userId, Guid productId, UpdateProductModelDto updatedProduct)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return ProductErrors.RestaurantUserNotFound;
        }

        var product = await productRepository.GetById(productId);
        if (product is null || product.ChainId != restaurantUser.ChainId)
        {
            return ProductErrors.ProductNotFound;
        }

        var nameTaken = await productRepository.Any(otherProduct =>
            otherProduct.Id != productId && otherProduct.ChainId == restaurantUser.ChainId && otherProduct.Name == updatedProduct.Name);
        if (nameTaken)
        {
            return ProductErrors.ProductNameAlreadyExists;
        }

        product.UpdateDetails(updatedProduct.Name, updatedProduct.Category, updatedProduct.UnitOfMeasure);
        await productRepository.SaveChanges();

        return product.ToProductModelDto();
    }

    public async Task<Result> LinkSupplierProduct(Guid userId, Guid productId, Guid supplierId)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return ProductErrors.RestaurantUserNotFound;
        }

        var product = await productRepository.GetById(productId);
        if (product is null || product.ChainId != restaurantUser.ChainId)
        {
            return ProductErrors.ProductNotFound;
        }

        var supplier = await supplierRepository.GetById(supplierId);
        if (supplier is null || supplier.ChainId != restaurantUser.ChainId)
        {
            return ProductErrors.SupplierNotFound;
        }

        var alreadyLinked = await supplierProductRepository.Any(supplierProduct =>
            supplierProduct.SupplierId == supplierId && supplierProduct.ProductId == productId);
        if (alreadyLinked)
        {
            return ProductErrors.SupplierProductAlreadyLinked;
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
            return ProductErrors.RestaurantUserNotFound;
        }

        var product = await productRepository.GetById(productId);
        if (product is null || product.ChainId != restaurantUser.ChainId)
        {
            return ProductErrors.ProductNotFound;
        }

        var supplierProducts = await supplierProductRepository.GetAllWhere(supplierProduct => supplierProduct.ProductId == productId);
        var supplierIds = supplierProducts.Select(supplierProduct => supplierProduct.SupplierId).ToList();
        var suppliers = await supplierRepository.GetAllWhere(supplier => supplierIds.Contains(supplier.Id));

        return supplierProducts.ToSupplierOfferModelDtos(suppliers);
    }

    public async Task<Result<IReadOnlyList<ProductOfferModelDto>>> ListProductsForSupplier(Guid userId, Guid supplierId)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return ProductErrors.RestaurantUserNotFound;
        }

        var supplier = await supplierRepository.GetById(supplierId);
        if (supplier is null || supplier.ChainId != restaurantUser.ChainId)
        {
            return ProductErrors.SupplierNotFound;
        }

        var supplierProducts = await supplierProductRepository.GetAllWhere(supplierProduct => supplierProduct.SupplierId == supplierId);
        var productIds = supplierProducts.Select(supplierProduct => supplierProduct.ProductId).ToList();
        var products = await productRepository.GetAllWhere(product => productIds.Contains(product.Id));

        return supplierProducts.ToProductOfferModelDtos(products);
    }
}
