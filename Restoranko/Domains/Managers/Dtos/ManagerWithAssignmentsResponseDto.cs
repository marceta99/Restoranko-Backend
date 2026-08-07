using Restoranko.Domains.User.Domain.Models;

namespace Restoranko.Domains.Managers.Dtos;

public sealed record ManagerWithAssignmentsResponseDto(
    Guid Id,
    string Email,
    string FullName,
    ManagerType ManagerType,
    string PhoneNumber,
    ManagerAssignmentStatus AssignmentStatus,
    IReadOnlyList<AssignedRestaurantDto> AssignedRestaurants);
