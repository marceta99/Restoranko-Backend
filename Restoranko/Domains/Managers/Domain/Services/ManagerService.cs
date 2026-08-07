using Restoranko.Domains.Auth.Ports.Input;
using Restoranko.Domains.Chains.Domain.Models;
using Restoranko.Domains.Managers.Domain.Models;
using Restoranko.Domains.Managers.Dtos;
using Restoranko.Domains.Managers.Mappers;
using Restoranko.Domains.Managers.Ports.Input;
using Restoranko.Domains.Restaurants.Domain.Models;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Infrastructure.Persistence;
using Restoranko.Shared;
using UserEntity = Restoranko.Domains.User.Domain.Models.User;

namespace Restoranko.Domains.Managers.Domain.Services;

public sealed class ManagerService(
    IRepository<RestaurantManager> managerRepository,
    IRepository<RestaurantUser> restaurantUserRepository,
    IRepository<UserEntity> userRepository,
    IRepository<RestaurantChain> chainRepository,
    IRepository<Restaurant> restaurantRepository,
    IRepository<RestaurantManagerAssignment> assignmentRepository,
    IAuthService authService) : IManagerService
{
    public async Task<Result<ManagerResponseDto>> CreateManager(Guid userId, string email, string fullName, ManagerType managerType, string phoneNumber)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return ManagerErrors.CallerHasNoChain;
        }

        var emailTaken = await userRepository.Any(user => user.Email == email);
        if (emailTaken)
        {
            return ManagerErrors.EmailAlreadyExists;
        }

        var chain = await chainRepository.GetById(restaurantUser.ChainId);
        if (chain is null)
        {
            return ManagerErrors.CallerHasNoChain;
        }

        var placeholderPasswordHash = authService.GeneratePlaceholderPasswordHash();
        var manager = new RestaurantManager(email, placeholderPasswordHash, fullName, restaurantUser.ChainId, managerType, phoneNumber);
        await managerRepository.Add(manager);
        await managerRepository.SaveChanges();

        var inviteResult = await authService.InviteUser(manager, chain.Name);
        if (!inviteResult.IsSuccess)
        {
            return inviteResult.Error;
        }

        return new ManagerResponseDto(manager.Id, manager.Email, manager.FullName, manager.ManagerType, manager.PhoneNumber);
    }

    public async Task<Result<IReadOnlyList<ManagerWithAssignmentsResponseDto>>> ListChainManagers(Guid userId)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return ManagerErrors.CallerHasNoChain;
        }

        var managers = await managerRepository.GetAllWhere(manager => manager.ChainId == restaurantUser.ChainId);
        var managerIds = managers.Select(manager => manager.Id).ToList();

        var assignments = await assignmentRepository.GetAllWhere(assignment => managerIds.Contains(assignment.ManagerId));
        var restaurantIds = assignments.Select(assignment => assignment.RestaurantId).Distinct().ToList();
        var restaurants = await restaurantRepository.GetAllWhere(restaurant => restaurantIds.Contains(restaurant.Id));

        return managers.Select(manager => manager.ToManagerWithAssignmentsResponseDto(assignments, restaurants)).ToList();
    }

    public async Task<Result> AssignManagerToRestaurant(Guid userId, Guid managerId, Guid restaurantId)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return ManagerErrors.CallerHasNoChain;
        }

        var manager = await managerRepository.GetById(managerId);
        if (manager is null || manager.ChainId != restaurantUser.ChainId)
        {
            return ManagerErrors.ManagerNotFound;
        }

        var restaurant = await restaurantRepository.GetById(restaurantId);
        if (restaurant is null || restaurant.ChainId != restaurantUser.ChainId)
        {
            return ManagerErrors.RestaurantNotFound;
        }

        var alreadyAssigned = await assignmentRepository.Any(assignment =>
            assignment.ManagerId == managerId && assignment.RestaurantId == restaurantId);
        if (alreadyAssigned)
        {
            return ManagerErrors.AlreadyAssigned;
        }

        var assignment = new RestaurantManagerAssignment(managerId, restaurantId);
        await assignmentRepository.Add(assignment);
        await assignmentRepository.SaveChanges();

        return Result.Success();
    }

    public async Task<Result> UnassignManagerFromRestaurant(Guid userId, Guid managerId, Guid restaurantId)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return ManagerErrors.CallerHasNoChain;
        }

        var manager = await managerRepository.GetById(managerId);
        if (manager is null || manager.ChainId != restaurantUser.ChainId)
        {
            return ManagerErrors.ManagerNotFound;
        }

        var assignment = await assignmentRepository.GetFirstWhere(assignment =>
            assignment.ManagerId == managerId && assignment.RestaurantId == restaurantId);
        if (assignment is null)
        {
            return ManagerErrors.AssignmentNotFound;
        }

        assignmentRepository.Remove(assignment);
        await assignmentRepository.SaveChanges();

        return Result.Success();
    }
}
