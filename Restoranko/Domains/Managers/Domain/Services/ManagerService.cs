using Restoranko.Domains.Auth.Ports.Input;
using Restoranko.Domains.Chains.Domain.Models;
using Restoranko.Domains.Managers.Dtos;
using Restoranko.Domains.Managers.Ports.Input;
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
}
