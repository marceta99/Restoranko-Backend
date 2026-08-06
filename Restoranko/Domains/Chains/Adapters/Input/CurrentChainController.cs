using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restoranko.Domains.Chains.Ports.Input;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Infrastructure.Web;

namespace Restoranko.Domains.Chains.Adapters.Input;

[ApiController]
[Route("api/chains/current")]
[Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
public sealed class CurrentChainController(IChainService chainService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetCurrentChain()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }

        var currentChain = await chainService.GetCurrentChain(userId);

        return currentChain.IsSuccess
            ? Ok(currentChain.Value)
            : currentChain.Error.ToErrorResponse();
    }
}
