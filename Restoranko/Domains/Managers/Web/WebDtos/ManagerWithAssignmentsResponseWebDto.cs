using Restoranko.Domains.Managers.Domain.DomainModelDtos;
using Restoranko.Domains.User.Domain.Models;

namespace Restoranko.Domains.Managers.Web.WebDtos;

public sealed record ManagerWithAssignmentsResponseWebDto(
    Guid Id,
    string Email,
    string FullName,
    ManagerType ManagerType,
    string PhoneNumber,
    ManagerAssignmentStatus AssignmentStatus,
    IReadOnlyList<AssignedRestaurantWebDto> AssignedRestaurants);
