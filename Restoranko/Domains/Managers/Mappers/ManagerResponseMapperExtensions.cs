using Restoranko.Domains.Managers.Domain.Models;
using Restoranko.Domains.Managers.Dtos;
using Restoranko.Domains.Restaurants.Domain.Models;
using Restoranko.Domains.User.Domain.Models;

namespace Restoranko.Domains.Managers.Mappers;

public static class ManagerResponseMapperExtensions
{
    public static ManagerWithAssignmentsResponseDto ToManagerWithAssignmentsResponseDto(
        this RestaurantManager manager,
        IEnumerable<RestaurantManagerAssignment> assignments,
        IEnumerable<Restaurant> restaurants)
    {
        var restaurantsById = restaurants.ToDictionary(restaurant => restaurant.Id);

        var assignedRestaurants = assignments
            .Where(assignment => assignment.ManagerId == manager.Id)
            .Select(assignment => restaurantsById[assignment.RestaurantId])
            .Select(restaurant => new AssignedRestaurantDto(restaurant.Id, restaurant.Name))
            .ToList();

        var assignmentStatus = assignedRestaurants.Count > 0
            ? ManagerAssignmentStatus.Assigned
            : ManagerAssignmentStatus.NotAssigned;

        return new ManagerWithAssignmentsResponseDto(
            manager.Id,
            manager.Email,
            manager.FullName,
            manager.ManagerType,
            manager.PhoneNumber,
            assignmentStatus,
            assignedRestaurants);
    }
}
