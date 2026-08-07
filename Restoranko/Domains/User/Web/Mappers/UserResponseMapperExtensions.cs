using Restoranko.Domains.User.Domain.Models;
using Restoranko.Domains.User.Web.WebDtos;
using UserEntity = Restoranko.Domains.User.Domain.Models.User;

namespace Restoranko.Domains.User.Web.Mappers;

public static class UserResponseMapperExtensions
{
    public static MeResponseWebDto ToMeResponseWebDto(this UserEntity user)
    {
        return user switch
        {
            RestaurantManager manager => new MeResponseWebDto(
                manager.Id, manager.Email, manager.FullName, manager.Role,
                manager.ChainId, manager.ManagerType, manager.PhoneNumber),

            RestaurantChainAdmin chainAdmin => new MeResponseWebDto(
                chainAdmin.Id, chainAdmin.Email, chainAdmin.FullName, chainAdmin.Role,
                chainAdmin.ChainId, null, null),

            _ => new MeResponseWebDto(user.Id, user.Email, user.FullName, user.Role, null, null, null)
        };
    }
}
