using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restoranko.Domains.Restaurants.Dtos;
using Restoranko.Domains.Restaurants.Mappers;
using Restoranko.Domains.Restaurants.Ports.Input;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Infrastructure.Web;

namespace Restoranko.Domains.Restaurants.Adapters.Input;

[ApiController]
[Route("api/restaurants")]
public sealed class RestaurantController(IRestaurantService restaurantService) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> CreateRestaurant(CreateRestaurantRequestDto request)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var address = request.Address.ToAddress();
        var deliveryAddress = request.DeliveryAddress.ToAddress();

        var createdRestaurantResult = await restaurantService.CreateRestaurant(userId, request.Name, address, deliveryAddress);

        return createdRestaurantResult.IsSuccess
            ? Ok(createdRestaurantResult.Value)
            : createdRestaurantResult.Error.ToErrorResponse();
    }

    [HttpGet]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> ListRestaurants()
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var restaurantsResult = await restaurantService.ListRestaurants(userId);

        return restaurantsResult.IsSuccess
            ? Ok(restaurantsResult.Value)
            : restaurantsResult.Error.ToErrorResponse();
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> UpdateRestaurant(Guid id, UpdateRestaurantRequestDto request)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var address = request.Address.ToAddress();
        var deliveryAddress = request.DeliveryAddress.ToAddress();

        var updatedRestaurantResult = await restaurantService.UpdateRestaurant(userId, id, request.Name, address, deliveryAddress);

        return updatedRestaurantResult.IsSuccess
            ? Ok(updatedRestaurantResult.Value)
            : updatedRestaurantResult.Error.ToErrorResponse();
    }
}
