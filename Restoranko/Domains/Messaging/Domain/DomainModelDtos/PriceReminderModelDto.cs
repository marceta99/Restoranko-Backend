using Restoranko.Domains.Messaging.Domain.Models;
using Restoranko.Domains.Suppliers.Domain.Models;

namespace Restoranko.Domains.Messaging.Domain.DomainModelDtos;

public sealed record PriceReminderModelDto(
    Guid Id,
    string SalesRepresentativeFullName,
    Channel Channel,
    string ToAddress,
    MessageStatus Status,
    string? Error,
    DateTime CreatedAt,
    DateTime? SentAt);
