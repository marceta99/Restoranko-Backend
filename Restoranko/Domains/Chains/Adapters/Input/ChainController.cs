using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restoranko.Domains.Chains.Ports.Input;
using Restoranko.Domains.User.Domain.Models;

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
}
