namespace Restoranko.Domains.Ordering.Domain.DomainModelDtos;

public sealed record CartOrderItemModelDto(Guid SupplierId, Guid ProductId, decimal Quantity);
