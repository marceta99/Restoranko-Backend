using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restoranko.Domains.Managers.Dtos;
using Restoranko.Domains.Managers.Ports.Input;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Infrastructure.Web;

namespace Restoranko.Domains.Managers.Adapters.Input;

[ApiController]
[Route("api/managers")]
public sealed class ManagerController(IManagerService managerService) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> CreateManager(CreateManagerRequestDto request)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var createdManagerResult = await managerService.CreateManager(userId, request.Email, request.FullName, request.ManagerType, request.PhoneNumber);

        return createdManagerResult.IsSuccess
            ? Ok(createdManagerResult.Value)
            : createdManagerResult.Error.ToErrorResponse();
    }

    [HttpGet]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> ListManagers()
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var managersResult = await managerService.ListChainManagers(userId);

        return managersResult.IsSuccess
            ? Ok(managersResult.Value)
            : managersResult.Error.ToErrorResponse();
    }

    [HttpPost("{managerId:guid}/restaurants/{restaurantId:guid}")]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> AssignManagerToRestaurant(Guid managerId, Guid restaurantId)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var assignResult = await managerService.AssignManagerToRestaurant(userId, managerId, restaurantId);

        return assignResult.IsSuccess
            ? NoContent()
            : assignResult.Error.ToErrorResponse();
    }

    [HttpDelete("{managerId:guid}/restaurants/{restaurantId:guid}")]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> UnassignManagerFromRestaurant(Guid managerId, Guid restaurantId)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var unassignResult = await managerService.UnassignManagerFromRestaurant(userId, managerId, restaurantId);

        return unassignResult.IsSuccess
            ? NoContent()
            : unassignResult.Error.ToErrorResponse();
    }
}
