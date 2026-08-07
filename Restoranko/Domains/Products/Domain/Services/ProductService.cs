using Restoranko.Domains.Products.Domain.DomainModelDtos;
using Restoranko.Domains.Products.Domain.Mappers;
using Restoranko.Domains.Products.Domain.Models;
using Restoranko.Domains.Products.Ports.Input;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Infrastructure.Persistence;
using Restoranko.Shared;

namespace Restoranko.Domains.Products.Domain.Services;

public sealed class ProductService(
    IRepository<Product> productRepository,
    IRepository<RestaurantUser> restaurantUserRepository) : IProductService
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
}
