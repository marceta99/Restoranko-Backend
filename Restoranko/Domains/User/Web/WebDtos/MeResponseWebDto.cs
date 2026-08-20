using Restoranko.Domains.User.Domain.Models;

namespace Restoranko.Domains.User.Web.WebDtos;

public sealed record MeResponseWebDto(
    Guid Id,
    string Email,
    string FullName,
    Role Role,
    Guid? ChainId,
    ManagerType? ManagerType,
    string? PhoneNumber,
    IReadOnlyList<AssignedRestaurantResponseWebDto> AssignedRestaurants);
