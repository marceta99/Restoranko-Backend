using Restoranko.Domains.User.Domain.Models;

namespace Restoranko.Domains.Managers.Domain.DomainModelDtos;

public sealed record ManagerWithAssignmentsModelDto(
    Guid Id,
    string Email,
    string FullName,
    ManagerType ManagerType,
    string PhoneNumber,
    ManagerAssignmentStatus AssignmentStatus,
    IReadOnlyList<AssignedRestaurantModelDto> AssignedRestaurants);
