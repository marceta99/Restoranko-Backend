using Restoranko.Domains.Managers.Dtos;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Shared;

namespace Restoranko.Domains.Managers.Ports.Input;

public interface IManagerService
{
    Task<Result<ManagerResponseDto>> CreateManager(Guid userId, string email, string fullName, ManagerType managerType, string phoneNumber);

    Task<Result<IReadOnlyList<ManagerWithAssignmentsResponseDto>>> ListChainManagers(Guid userId);

    Task<Result> AssignManagerToRestaurant(Guid userId, Guid managerId, Guid restaurantId);

    Task<Result> UnassignManagerFromRestaurant(Guid userId, Guid managerId, Guid restaurantId);
}
