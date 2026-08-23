using Restoranko.Domains.Managers.Domain.DomainModelDtos;
using Restoranko.Domains.Managers.Web.WebDtos;

namespace Restoranko.Domains.Managers.Web.Mappers;

public static class ManagerResponseMapperExtensions
{
    public static ManagerResponseWebDto ToManagerResponseWebDto(this ManagerModelDto managerModelDto) =>
        new(managerModelDto.Id, managerModelDto.Email, managerModelDto.FullName, managerModelDto.ManagerType, managerModelDto.PhoneNumber);

    public static AssignedRestaurantWebDto ToAssignedRestaurantWebDto(this AssignedRestaurantModelDto assignedRestaurantModelDto) =>
        new(assignedRestaurantModelDto.Id, assignedRestaurantModelDto.Name, assignedRestaurantModelDto.Street, assignedRestaurantModelDto.City);

    public static ManagerWithAssignmentsResponseWebDto ToManagerWithAssignmentsResponseWebDto(this ManagerWithAssignmentsModelDto managerWithAssignmentsModelDto) =>
        new(
            managerWithAssignmentsModelDto.Id,
            managerWithAssignmentsModelDto.Email,
            managerWithAssignmentsModelDto.FullName,
            managerWithAssignmentsModelDto.ManagerType,
            managerWithAssignmentsModelDto.PhoneNumber,
            managerWithAssignmentsModelDto.AssignmentStatus,
            managerWithAssignmentsModelDto.AssignedRestaurants.Select(restaurant => restaurant.ToAssignedRestaurantWebDto()).ToList());
}
