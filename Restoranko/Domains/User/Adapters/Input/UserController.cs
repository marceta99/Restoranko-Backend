using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restoranko.Domains.User.Mappers;
using Restoranko.Domains.User.Ports.Input;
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
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }

        var currentUser = await userService.GetCurrentUser(userId);
        if (!currentUser.IsSuccess)
        {
            return currentUser.Error.ToErrorResponse();
        }

        return Ok(currentUser.Value.ToMeResponseDto());
    }
}
