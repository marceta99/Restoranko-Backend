using Microsoft.AspNetCore.Mvc;
using Restoranko.Domains.Pricing.Ports.Input;
using Restoranko.Domains.Pricing.Web.Mappers;
using Restoranko.Infrastructure.Web;

namespace Restoranko.Domains.Pricing.Adapters.Input;

[ApiController]
[Route("api/public/price-updates")]
public sealed class PublicPriceController(IPriceService priceService) : ControllerBase
{
    [HttpGet("{token:guid}")]
    public async Task<IActionResult> ResolveByToken(Guid token)
    {
        var supplierPriceProfileResult = await priceService.ResolveByToken(token);

        return supplierPriceProfileResult.IsSuccess
            ? Ok(supplierPriceProfileResult.Value.ToSupplierPriceProfileResponseWebDto())
            : supplierPriceProfileResult.Error.ToErrorResponse();
    }
}
