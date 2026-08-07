using Restoranko.Domains.Restaurants.Domain.Models;
using Restoranko.Domains.Restaurants.Dtos;
using Restoranko.Shared;

namespace Restoranko.Domains.Restaurants.Ports.Input;

public interface IRestaurantService
{
    Task<Result<RestaurantResponseDto>> CreateRestaurant(Guid userId, string name, Address address, Address deliveryAddress);

    Task<Result<IReadOnlyList<RestaurantResponseDto>>> ListRestaurants(Guid userId);
}
