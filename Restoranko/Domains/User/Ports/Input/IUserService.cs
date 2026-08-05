using Restoranko.Shared;
using UserEntity = Restoranko.Domains.User.Domain.Models.User;

namespace Restoranko.Domains.User.Ports.Input;

public interface IUserService
{
    Task<Result<UserEntity>> GetCurrentUser(Guid userId);
}
