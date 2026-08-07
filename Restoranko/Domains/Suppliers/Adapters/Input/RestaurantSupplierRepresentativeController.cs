using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restoranko.Domains.Suppliers.Ports.Input;
using Restoranko.Domains.Suppliers.Web.WebDtos;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Infrastructure.Web;

namespace Restoranko.Domains.Suppliers.Adapters.Input;

[ApiController]
[Route("api/suppliers/{supplierId:guid}/restaurants/{restaurantId:guid}/representative")]
public sealed class RestaurantSupplierRepresentativeController(ISupplierService supplierService) : ControllerBase
{
    [HttpPut]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> SetRestaurantRepresentative(Guid supplierId, Guid restaurantId, SetRestaurantRepresentativeRequestWebDto request)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var setResult = await supplierService.SetRestaurantRepresentative(userId, supplierId, restaurantId, request.SalesRepresentativeId);

        return setResult.IsSuccess
            ? NoContent()
            : setResult.Error.ToErrorResponse();
    }
}
