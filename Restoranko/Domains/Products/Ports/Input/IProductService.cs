using Restoranko.Domains.Products.Domain.DomainModelDtos;
using Restoranko.Shared;

namespace Restoranko.Domains.Products.Ports.Input;

public interface IProductService
{
    Task<Result<ProductModelDto>> CreateProduct(Guid userId, CreateProductModelDto newProduct);
}
