using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restoranko.Domains.Chains.Ports.Input;
using Restoranko.Domains.Chains.Web.Mappers;
using Restoranko.Domains.Chains.Web.WebDtos;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Infrastructure.Web;

namespace Restoranko.Domains.Chains.Adapters.Input;

[ApiController]
[Route("api/chains")]
public sealed class ChainController(IChainService chainService) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = nameof(Role.SuperAdmin))]
    public async Task<IActionResult> ListChains()
    {
        var chains = await chainService.ListChains();

        return Ok(chains.Select(chain => chain.ToChainListItemResponseWebDto()));
    }

    [HttpGet("current")]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> GetCurrentChain()
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var currentChain = await chainService.GetCurrentChain(userId);

        return currentChain.IsSuccess
            ? Ok(currentChain.Value.ToChainListItemResponseWebDto())
            : currentChain.Error.ToErrorResponse();
    }

    [HttpPut("current")]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> UpdateCurrentChain([FromForm] UpdateChainRequestWebDto request)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var updatedChain = await chainService.UpdateChain(userId, request.ToUpdateChainModelDto());

        return updatedChain.IsSuccess
            ? Ok(updatedChain.Value.ToChainListItemResponseWebDto())
            : updatedChain.Error.ToErrorResponse();
    }

    [HttpGet("{id:guid}")]
    [Authorize(Policy = nameof(Role.SuperAdmin))]
    public async Task<IActionResult> GetChainDetails(Guid id)
    {
        var chainDetails = await chainService.GetChainDetails(id);

        return chainDetails.IsSuccess
            ? Ok(chainDetails.Value.ToChainListItemResponseWebDto())
            : chainDetails.Error.ToErrorResponse();
    }

    [HttpPost]
    [Authorize(Policy = nameof(Role.SuperAdmin))]
    public async Task<IActionResult> CreateChain([FromForm] CreateChainRequestWebDto request)
    {
        var createdChain = await chainService.CreateChain(request.ToCreateChainModelDto());

        return createdChain.IsSuccess
            ? Ok(createdChain.Value.ToChainListItemResponseWebDto())
            : createdChain.Error.ToErrorResponse();
    }

    [HttpPost("{id:guid}/resend-invite")]
    [Authorize(Policy = nameof(Role.SuperAdmin))]
    public async Task<IActionResult> ResendInvite(Guid id)
    {
        var resendResult = await chainService.ResendInvite(id);

        return resendResult.IsSuccess
            ? NoContent()
            : resendResult.Error.ToErrorResponse();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = nameof(Role.SuperAdmin))]
    public async Task<IActionResult> DeleteChain(Guid id)
    {
        var deleteResult = await chainService.DeleteChain(id);

        return deleteResult.IsSuccess
            ? NoContent()
            : deleteResult.Error.ToErrorResponse();
    }
}
