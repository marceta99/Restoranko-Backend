using Restoranko.Domains.User.Domain.Models;
using Restoranko.Domains.User.Dtos;
using UserEntity = Restoranko.Domains.User.Domain.Models.User;

namespace Restoranko.Domains.User.Mappers;

public static class UserResponseMapperExtensions
{
    public static MeResponseDto ToMeResponseDto(this UserEntity user)
    {
        return user switch
        {
            RestaurantManager manager => new MeResponseDto(
                manager.Id, manager.Email, manager.FullName, manager.Role,
                manager.ChainId, manager.ManagerType, manager.PhoneNumber),

            RestaurantChainAdmin chainAdmin => new MeResponseDto(
                chainAdmin.Id, chainAdmin.Email, chainAdmin.FullName, chainAdmin.Role,
                chainAdmin.ChainId, null, null),

            _ => new MeResponseDto(user.Id, user.Email, user.FullName, user.Role, null, null, null)
        };
    }
}
