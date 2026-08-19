using Restoranko.Domains.Ordering.Domain.Models;

namespace Restoranko.Domains.Ordering.Web.WebDtos;

public sealed record UpdateDeliveryStatusRequestDto(DeliveryOutcome DeliveryOutcome, string? DeliveryNote);
