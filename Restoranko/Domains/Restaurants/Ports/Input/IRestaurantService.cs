using Restoranko.Domains.Restaurants.Domain.DomainModelDtos;
using Restoranko.Shared;

namespace Restoranko.Domains.Restaurants.Ports.Input;

public interface IRestaurantService
{
    Task<Result<RestaurantModelDto>> CreateRestaurant(Guid userId, CreateRestaurantModelDto request);

    Task<Result<IReadOnlyList<RestaurantModelDto>>> ListRestaurants(Guid userId);

    Task<Result<RestaurantModelDto>> UpdateRestaurant(Guid userId, Guid restaurantId, UpdateRestaurantModelDto request);
}
