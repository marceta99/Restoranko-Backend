using Restoranko.Domains.Restaurants.Domain.Models;
using Restoranko.Domains.Restaurants.Dtos;
using Restoranko.Domains.Restaurants.Mappers;
using Restoranko.Domains.Restaurants.Ports.Input;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Infrastructure.Persistence;
using Restoranko.Shared;

namespace Restoranko.Domains.Restaurants.Domain.Services;

public sealed class RestaurantService(
    IRepository<Restaurant> restaurantRepository,
    IRepository<RestaurantUser> restaurantUserRepository) : IRestaurantService
{
    public async Task<Result<RestaurantResponseDto>> CreateRestaurant(Guid userId, string name, Address address, Address deliveryAddress)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return RestaurantErrors.CallerHasNoChain;
        }

        var restaurant = new Restaurant(restaurantUser.ChainId, name, address, deliveryAddress);

        var createdRestaurant = await restaurantRepository.AddAndReturn(restaurant);
        await restaurantRepository.SaveChanges();

        return createdRestaurant.ToRestaurantResponseDto();
    }

    public async Task<Result<IReadOnlyList<RestaurantResponseDto>>> ListRestaurants(Guid userId)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return RestaurantErrors.CallerHasNoChain;
        }

        var restaurants = await restaurantRepository.GetAllWhere(restaurant => restaurant.ChainId == restaurantUser.ChainId);

        return restaurants.Select(restaurant => restaurant.ToRestaurantResponseDto()).ToList();
    }

    public async Task<Result<RestaurantResponseDto>> UpdateRestaurant(Guid userId, Guid restaurantId, string name, Address address, Address deliveryAddress)
    {
        var restaurantUser = await restaurantUserRepository.GetById(userId);
        if (restaurantUser is null)
        {
            return RestaurantErrors.CallerHasNoChain;
        }

        var restaurant = await restaurantRepository.GetById(restaurantId);
        if (restaurant is null || restaurant.ChainId != restaurantUser.ChainId)
        {
            return RestaurantErrors.RestaurantNotFound;
        }

        restaurant.UpdateDetails(name, address, deliveryAddress);
        await restaurantRepository.SaveChanges();

        return restaurant.ToRestaurantResponseDto();
    }
}
