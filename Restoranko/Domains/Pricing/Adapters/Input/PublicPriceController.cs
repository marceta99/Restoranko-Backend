using Microsoft.AspNetCore.Mvc;
using Restoranko.Domains.Pricing.Ports.Input;
using Restoranko.Domains.Pricing.Web.Mappers;
using Restoranko.Domains.Pricing.Web.WebDtos;
using Restoranko.Infrastructure.Web;

namespace Restoranko.Domains.Pricing.Adapters.Input;

[ApiController]
[Route("api/public/price-updates")]
public sealed class PublicPriceController(IPriceService priceService) : ControllerBase
{
    [HttpGet("{token:guid}")]
    public async Task<IActionResult> GetSupplierProductsPricesWithToken(Guid token)
    {
        var supplierPriceProfileResult = await priceService.ResolveByToken(token);

        return supplierPriceProfileResult.IsSuccess
            ? Ok(supplierPriceProfileResult.Value.ToSupplierPriceProfileResponseWebDto())
            : supplierPriceProfileResult.Error.ToErrorResponse();
    }

    [HttpPut("{token:guid}/products/{productId:guid}")]
    public async Task<IActionResult> UpdatePrice(Guid token, Guid productId, SetPriceRequestWebDto request)
    {
        var priceChangeResult = await priceService.UpdatePriceByToken(token, productId, request.NewPrice);

        return priceChangeResult.IsSuccess
            ? Ok(priceChangeResult.Value.ToPriceChangeResponseWebDto())
            : priceChangeResult.Error.ToErrorResponse();
    }
}
