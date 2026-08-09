using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restoranko.Domains.Pricing.Ports.Input;
using Restoranko.Domains.Pricing.Web.Mappers;
using Restoranko.Domains.Pricing.Web.WebDtos;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Infrastructure.Web;

namespace Restoranko.Domains.Pricing.Adapters.Input;

[ApiController]
[Route("api/suppliers/{supplierId:guid}/products/{productId:guid}/price")]
public sealed class PriceController(IPriceService priceService) : ControllerBase
{
    [HttpPut]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> SetPrice(Guid supplierId, Guid productId, SetPriceRequestWebDto request)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var priceChangeResult = await priceService.SetPrice(userId, supplierId, productId, request.NewPrice);

        return priceChangeResult.IsSuccess
            ? Ok(priceChangeResult.Value.ToPriceChangeResponseWebDto())
            : priceChangeResult.Error.ToErrorResponse();
    }

    [HttpGet("history")]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> GetPriceHistory(Guid supplierId, Guid productId)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var priceHistoryResult = await priceService.GetPriceHistory(userId, supplierId, productId);

        return priceHistoryResult.IsSuccess
            ? Ok(priceHistoryResult.Value.Select(priceChange => priceChange.ToPriceChangeResponseWebDto()))
            : priceHistoryResult.Error.ToErrorResponse();
    }

    [HttpPost("~/api/suppliers/{supplierId:guid}/price-token/regenerate")]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> RegenerateToken(Guid supplierId)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var tokenResult = await priceService.RegenerateToken(userId, supplierId);

        return tokenResult.IsSuccess
            ? Ok(new RegenerateTokenResponseWebDto(tokenResult.Value))
            : tokenResult.Error.ToErrorResponse();
    }
}
