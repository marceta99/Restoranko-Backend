using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restoranko.Domains.Ordering.Ports.Input;
using Restoranko.Domains.Ordering.Web.Mappers;
using Restoranko.Infrastructure.Web;

namespace Restoranko.Domains.Ordering.Adapters.Input;

[ApiController]
[Route("api/orders")]
public sealed class OrderController(IOrderService orderService) : ControllerBase
{
    [HttpGet("offers")]
    [Authorize(Policy = "RestaurantUser")]
    public async Task<IActionResult> SearchOffers(string? productName)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var offersResult = await orderService.SearchOffers(userId, productName);

        return offersResult.IsSuccess
            ? Ok(offersResult.Value.Select(offer => offer.ToOrderableOfferResponseWebDto()))
            : offersResult.Error.ToErrorResponse();
    }
}
