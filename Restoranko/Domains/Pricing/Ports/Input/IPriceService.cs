using Restoranko.Domains.Pricing.Domain.DomainModelDtos;
using Restoranko.Shared;

namespace Restoranko.Domains.Pricing.Ports.Input;

public interface IPriceService
{
    Task<Result<PriceChangeModelDto>> SetPrice(Guid userId, Guid supplierId, Guid productId, decimal newPrice);
    Task<Result<IReadOnlyList<PriceChangeModelDto>>> GetPriceHistory(Guid userId, Guid supplierId, Guid productId);
    Task<Result<SupplierPriceProfileModelDto>> ResolveByToken(Guid token);
    Task<Result<PriceChangeModelDto>> UpdatePriceByToken(Guid token, Guid productId, decimal newPrice);
    Task<Result<Guid>> RegenerateToken(Guid userId, Guid supplierId);
}
