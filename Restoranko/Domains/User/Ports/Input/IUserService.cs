using Restoranko.Domains.Managers.Domain.DomainModelDtos;
using Restoranko.Shared;
using UserEntity = Restoranko.Domains.User.Domain.Models.User;

namespace Restoranko.Domains.User.Ports.Input;

public interface IUserService
{
    Task<Result<UserEntity>> GetCurrentUser(Guid userId);
    Task<Result<UserEntity>> UpdateProfile(Guid userId, string fullName, string? phoneNumber);
    Task<IReadOnlyList<AssignedRestaurantModelDto>> GetAssignedRestaurants(UserEntity user);
}
