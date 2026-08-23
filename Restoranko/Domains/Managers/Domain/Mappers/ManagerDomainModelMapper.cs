using Restoranko.Domains.Managers.Domain.DomainModelDtos;
using Restoranko.Domains.Managers.Domain.Models;
using Restoranko.Domains.Restaurants.Domain.Models;
using Restoranko.Domains.User.Domain.Models;

namespace Restoranko.Domains.Managers.Domain.Mappers;

public static class ManagerDomainModelMapper
{
    public static ManagerModelDto ToManagerModelDto(this RestaurantManager manager) =>
        new(manager.Id, manager.Email, manager.FullName, manager.ManagerType, manager.PhoneNumber);

    public static ManagerWithAssignmentsModelDto ToManagerWithAssignmentsModelDto(
        this RestaurantManager manager,
        IEnumerable<RestaurantManagerAssignment> assignments,
        IEnumerable<Restaurant> restaurants)
    {
        var restaurantsById = restaurants.ToDictionary(restaurant => restaurant.Id);

        var assignedRestaurants = assignments
            .Where(assignment => assignment.ManagerId == manager.Id)
            .Select(assignment => restaurantsById[assignment.RestaurantId])
            .Select(restaurant => new AssignedRestaurantModelDto(
                restaurant.Id, restaurant.Name, restaurant.Address.Street, restaurant.Address.City))
            .ToList();

        var assignmentStatus = assignedRestaurants.Count > 0
            ? ManagerAssignmentStatus.Assigned
            : ManagerAssignmentStatus.NotAssigned;

        return new ManagerWithAssignmentsModelDto(
            manager.Id,
            manager.Email,
            manager.FullName,
            manager.ManagerType,
            manager.PhoneNumber,
            assignmentStatus,
            assignedRestaurants);
    }
}
