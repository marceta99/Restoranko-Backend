using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restoranko.Domains.Restaurants.Ports.Input;
using Restoranko.Domains.Restaurants.Web.Mappers;
using Restoranko.Domains.Restaurants.Web.WebDtos;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Infrastructure.Web;

namespace Restoranko.Domains.Restaurants.Adapters.Input;

[ApiController]
[Route("api/restaurants")]
public sealed class RestaurantController(IRestaurantService restaurantService) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> CreateRestaurant([FromForm] CreateRestaurantRequestWebDto request)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var createdRestaurantResult = await restaurantService.CreateRestaurant(userId, request.ToCreateRestaurantModelDto());

        return createdRestaurantResult.IsSuccess
            ? Ok(createdRestaurantResult.Value.ToRestaurantResponseWebDto())
            : createdRestaurantResult.Error.ToErrorResponse();
    }

    [HttpGet]
    [Authorize(Policy = "RestaurantUser")]
    public async Task<IActionResult> ListRestaurants()
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var restaurantsResult = await restaurantService.ListRestaurants(userId);

        return restaurantsResult.IsSuccess
            ? Ok(restaurantsResult.Value.Select(restaurant => restaurant.ToRestaurantResponseWebDto()))
            : restaurantsResult.Error.ToErrorResponse();
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> UpdateRestaurant(Guid id, [FromForm] UpdateRestaurantRequestWebDto request)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var updatedRestaurantResult = await restaurantService.UpdateRestaurant(userId, id, request.ToUpdateRestaurantModelDto());

        return updatedRestaurantResult.IsSuccess
            ? Ok(updatedRestaurantResult.Value.ToRestaurantResponseWebDto())
            : updatedRestaurantResult.Error.ToErrorResponse();
    }
}
