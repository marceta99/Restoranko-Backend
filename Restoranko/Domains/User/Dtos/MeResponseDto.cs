using Restoranko.Domains.User.Domain.Models;

namespace Restoranko.Domains.User.Dtos;

public sealed record MeResponseDto(
    Guid Id,
    string Email,
    string FullName,
    Role Role,
    Guid? ChainId,
    ManagerType? ManagerType,
    string? PhoneNumber);
