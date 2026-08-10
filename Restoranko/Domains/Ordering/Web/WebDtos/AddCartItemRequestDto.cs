namespace Restoranko.Domains.Ordering.Web.WebDtos;

public sealed record AddCartItemRequestDto(Guid SupplierId, Guid ProductId, decimal Quantity);
