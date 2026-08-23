using Restoranko.Domains.Managers.Domain.DomainModelDtos;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Domains.User.Web.WebDtos;
using UserEntity = Restoranko.Domains.User.Domain.Models.User;

namespace Restoranko.Domains.User.Web.Mappers;

public static class UserResponseMapperExtensions
{
    public static MeResponseWebDto ToMeResponseWebDto(
        this UserEntity user, IReadOnlyList<AssignedRestaurantModelDto> assignedRestaurants)
    {
        var assignedRestaurantWebDtos = assignedRestaurants
            .Select(restaurant => new AssignedRestaurantResponseWebDto(restaurant.Id, restaurant.Name, restaurant.Street, restaurant.City))
            .ToList();

        return user switch
        {
            RestaurantManager manager => new MeResponseWebDto(
                manager.Id, manager.Email, manager.FullName, manager.Role,
                manager.ChainId, manager.ManagerType, manager.PhoneNumber, assignedRestaurantWebDtos),

            RestaurantUser restaurantUser => new MeResponseWebDto(
                restaurantUser.Id, restaurantUser.Email, restaurantUser.FullName, restaurantUser.Role,
                restaurantUser.ChainId, null, restaurantUser.PhoneNumber, assignedRestaurantWebDtos),

            _ => new MeResponseWebDto(user.Id, user.Email, user.FullName, user.Role, null, null, null, assignedRestaurantWebDtos)
        };
    }
}
