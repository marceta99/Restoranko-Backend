using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restoranko.Domains.User.Ports.Input;
using Restoranko.Domains.User.Web.Mappers;
using Restoranko.Domains.User.Web.WebDtos;
using Restoranko.Infrastructure.Web;

namespace Restoranko.Domains.User.Adapters.Input;

[ApiController]
[Route("api/users")]
[Authorize]
public sealed class UserController(IUserService userService) : ControllerBase
{
    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var currentUser = await userService.GetCurrentUser(userId);
        if (!currentUser.IsSuccess)
        {
            return currentUser.Error.ToErrorResponse();
        }

        var assignedRestaurants = await userService.GetAssignedRestaurants(currentUser.Value);

        return Ok(currentUser.Value.ToMeResponseWebDto(assignedRestaurants));
    }

    [HttpPut("me")]
    public async Task<IActionResult> UpdateProfile(UpdateProfileRequestWebDto request)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var updatedUser = await userService.UpdateProfile(userId, request.FullName, request.PhoneNumber);
        if (!updatedUser.IsSuccess)
        {
            return updatedUser.Error.ToErrorResponse();
        }

        var assignedRestaurants = await userService.GetAssignedRestaurants(updatedUser.Value);

        return Ok(updatedUser.Value.ToMeResponseWebDto(assignedRestaurants));
    }
}
