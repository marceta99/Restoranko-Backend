using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restoranko.Domains.SupplierProducts.Ports.Input;
using Restoranko.Domains.SupplierProducts.Web.Mappers;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Infrastructure.Web;

namespace Restoranko.Domains.SupplierProducts.Adapters.Input;

[ApiController]
public sealed class SupplierProductController(ISupplierProductService supplierProductService) : ControllerBase
{
    [HttpGet("api/suppliers/{supplierId:guid}/products")]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> ListProductsForSupplier(Guid supplierId)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var productsResult = await supplierProductService.ListProductsForSupplier(userId, supplierId);

        return productsResult.IsSuccess
            ? Ok(productsResult.Value.Select(offer => offer.ToProductOfferResponseWebDto()))
            : productsResult.Error.ToErrorResponse();
    }

    [HttpPost("api/products/{productId:guid}/suppliers/{supplierId:guid}")]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> LinkSupplierProduct(Guid productId, Guid supplierId)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var linkResult = await supplierProductService.LinkSupplierProduct(userId, productId, supplierId);

        return linkResult.IsSuccess
            ? NoContent()
            : linkResult.Error.ToErrorResponse();
    }

    [HttpGet("api/products/{productId:guid}/suppliers-offers")]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> ListOffersForProduct(Guid productId)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var offersResult = await supplierProductService.ListSuppliersOffersForProduct(userId, productId);

        return offersResult.IsSuccess
            ? Ok(offersResult.Value.Select(offer => offer.ToSupplierOfferResponseWebDto()))
            : offersResult.Error.ToErrorResponse();
    }
}
