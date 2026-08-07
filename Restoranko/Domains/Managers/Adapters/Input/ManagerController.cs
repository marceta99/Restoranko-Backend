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
}
