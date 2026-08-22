using Restoranko.Domains.Products.Domain.DomainModelDtos;
using Restoranko.Domains.Products.Domain.Mappers;
using Restoranko.Domains.Products.Domain.Models;
using Restoranko.Domains.Products.Ports.Input;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Infrastructure.InfrastructureDomains.Cloudinary;
using Restoranko.Infrastructure.Persistence;
using Restoranko.Shared;

namespace Restoranko.Domains.Products.Domain.Services;

public sealed class ProductService(
    IRepository<Product> productRepository,
    IRepository<RestaurantUser> restaurantUserRepository,
    IStorageService storageService) : IProductService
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

        string? pictureUrl = null;
        if (newProduct.Picture is not null)
        {
            var pictureUploadResult = await storageService.Upload(
                newProduct.Picture.Stream, newProduct.Picture.FileName, newProduct.Picture.ContentType, newProduct.Picture.SizeBytes, StorageFolders.Products);

            if (!pictureUploadResult.IsSuccess)
            {
                return pictureUploadResult.Error;
            }

            pictureUrl = pictureUploadResult.Value;
        }

        var product = new Product(restaurantUser.ChainId, newProduct.Name, newProduct.Category, newProduct.UnitOfMeasure, pictureUrl);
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

        var pictureUrl = product.PictureUrl;
        if (updatedProduct.Picture is not null)
        {
            var pictureUploadResult = await storageService.Upload(
                updatedProduct.Picture.Stream, updatedProduct.Picture.FileName, updatedProduct.Picture.ContentType, updatedProduct.Picture.SizeBytes, StorageFolders.Products);

            if (!pictureUploadResult.IsSuccess)
            {
                return pictureUploadResult.Error;
            }

            pictureUrl = pictureUploadResult.Value;
        }

        product.UpdateDetails(updatedProduct.Name, updatedProduct.Category, updatedProduct.UnitOfMeasure, pictureUrl);
        await productRepository.SaveChanges();

        return product.ToProductModelDto();
    }
}
