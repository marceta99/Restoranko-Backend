using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restoranko.Domains.Chains.Dtos;
using Restoranko.Domains.Chains.Ports.Input;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Infrastructure.Web;

namespace Restoranko.Domains.Chains.Adapters.Input;

[ApiController]
[Route("api/chains")]
[Authorize(Policy = nameof(Role.SuperAdmin))]
public sealed class ChainController(IChainService chainService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> ListChains()
    {
        var chains = await chainService.ListChains();

        return Ok(chains);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetChainDetails(Guid id)
    {
        var chainDetails = await chainService.GetChainDetails(id);

        return chainDetails.IsSuccess
            ? Ok(chainDetails.Value)
            : chainDetails.Error.ToErrorResponse();
    }

    [HttpPost]
    public async Task<IActionResult> CreateChain([FromForm] CreateChainRequestDto request)
    {
        ChainLogoUploadDto? logo = request.Logo is null
            ? null
            : new ChainLogoUploadDto(request.Logo.OpenReadStream(), request.Logo.FileName, request.Logo.ContentType, request.Logo.Length);

        var createdChain = await chainService.CreateChain(request.Name, logo, request.AdminEmail);

        return createdChain.IsSuccess
            ? Ok(createdChain.Value)
            : createdChain.Error.ToErrorResponse();
    }

    [HttpPost("{id:guid}/resend-invite")]
    public async Task<IActionResult> ResendInvite(Guid id)
    {
        var resendResult = await chainService.ResendInvite(id);

        return resendResult.IsSuccess
            ? NoContent()
            : resendResult.Error.ToErrorResponse();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteChain(Guid id)
    {
        var deleteResult = await chainService.DeleteChain(id);

        return deleteResult.IsSuccess
            ? NoContent()
            : deleteResult.Error.ToErrorResponse();
    }
}
