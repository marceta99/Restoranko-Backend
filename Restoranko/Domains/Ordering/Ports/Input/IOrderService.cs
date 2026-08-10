using Restoranko.Domains.Ordering.Domain.DomainModelDtos;
using Restoranko.Shared;

namespace Restoranko.Domains.Ordering.Ports.Input;

public interface IOrderService
{
    Task<Result<IReadOnlyList<OrderableOfferModelDto>>> SearchOffers(Guid userId, string? productName);
}
