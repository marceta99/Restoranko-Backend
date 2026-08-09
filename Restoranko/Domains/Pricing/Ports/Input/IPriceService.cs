using Restoranko.Domains.Pricing.Domain.DomainModelDtos;
using Restoranko.Shared;

namespace Restoranko.Domains.Pricing.Ports.Input;

public interface IPriceService
{
    Task<Result<PriceChangeModelDto>> SetPrice(Guid userId, Guid supplierId, Guid productId, decimal newPrice);
}
