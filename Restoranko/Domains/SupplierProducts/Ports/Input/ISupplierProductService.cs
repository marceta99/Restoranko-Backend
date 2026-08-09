using Restoranko.Domains.SupplierProducts.Domain.DomainModelDtos;
using Restoranko.Shared;

namespace Restoranko.Domains.SupplierProducts.Ports.Input;

public interface ISupplierProductService
{
    Task<Result> LinkSupplierProduct(Guid userId, Guid productId, Guid supplierId);

    Task<Result<IReadOnlyList<SupplierOfferModelDto>>> ListSuppliersOffersForProduct(Guid userId, Guid productId);

    Task<Result<IReadOnlyList<ProductOfferModelDto>>> ListProductsForSupplier(Guid userId, Guid supplierId);
}
