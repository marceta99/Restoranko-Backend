using Restoranko.Domains.Products.Domain.DomainModelDtos;
using Restoranko.Shared;

namespace Restoranko.Domains.Products.Ports.Input;

public interface IProductService
{
    Task<Result<ProductModelDto>> CreateProduct(Guid userId, CreateProductModelDto newProduct);

    Task<Result<IReadOnlyList<ProductModelDto>>> ListProducts(Guid userId, string? search);

    Task<Result<ProductModelDto>> UpdateProduct(Guid userId, Guid productId, UpdateProductModelDto updatedProduct);

    Task<Result> LinkSupplierProduct(Guid userId, Guid productId, Guid supplierId);

    Task<Result<IReadOnlyList<SupplierOfferModelDto>>> ListSuppliersOffersForProduct(Guid userId, Guid productId);

    Task<Result<IReadOnlyList<ProductOfferModelDto>>> ListProductsForSupplier(Guid userId, Guid supplierId);
}
