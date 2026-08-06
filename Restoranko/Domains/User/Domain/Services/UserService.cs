using Restoranko.Domains.User.Ports.Input;
using Restoranko.Infrastructure.Persistence;
using Restoranko.Shared;
using UserEntity = Restoranko.Domains.User.Domain.Models.User;

namespace Restoranko.Domains.User.Domain.Services;

public sealed class UserService(IRepository<UserEntity> userRepository) : IUserService
{
    public async Task<Result<UserEntity>> GetCurrentUser(Guid userId)
    {
        var user = await userRepository.GetById(userId);
        if (user is null)
        {
            return UserErrors.UserNotFound;
        }

        return user;
    }
}
