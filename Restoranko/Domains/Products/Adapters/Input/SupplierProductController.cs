using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restoranko.Domains.Products.Ports.Input;
using Restoranko.Domains.Products.Web.Mappers;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Infrastructure.Web;

namespace Restoranko.Domains.Products.Adapters.Input;

[ApiController]
[Route("api/suppliers/{supplierId:guid}/products")]
public sealed class SupplierProductController(IProductService productService) : ControllerBase
{
    [HttpGet]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> ListProductsForSupplier(Guid supplierId)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var productsResult = await productService.ListProductsForSupplier(userId, supplierId);

        return productsResult.IsSuccess
            ? Ok(productsResult.Value.Select(offer => offer.ToProductOfferResponseWebDto()))
            : productsResult.Error.ToErrorResponse();
    }
}
