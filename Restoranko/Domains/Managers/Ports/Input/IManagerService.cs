using Restoranko.Domains.Managers.Domain.DomainModelDtos;
using Restoranko.Shared;

namespace Restoranko.Domains.Managers.Ports.Input;

public interface IManagerService
{
    Task<Result<ManagerModelDto>> CreateManager(Guid userId, CreateManagerModelDto request);

    Task<Result<IReadOnlyList<ManagerWithAssignmentsModelDto>>> ListChainManagers(Guid userId);

    Task<Result> AssignManagerToRestaurant(Guid userId, Guid managerId, Guid restaurantId);

    Task<Result> UnassignManagerFromRestaurant(Guid userId, Guid managerId, Guid restaurantId);
}
