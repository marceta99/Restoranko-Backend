using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restoranko.Domains.Suppliers.Ports.Input;
using Restoranko.Domains.Suppliers.Web.Mappers;
using Restoranko.Domains.Suppliers.Web.WebDtos;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Infrastructure.Web;

namespace Restoranko.Domains.Suppliers.Adapters.Input;

[ApiController]
[Route("api/suppliers/{supplierId:guid}/sales-representatives")]
public sealed class SalesRepresentativeController(ISupplierService supplierService) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> CreateSalesRepresentative(Guid supplierId, CreateSalesRepresentativeRequestWebDto request)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var createdSalesRepresentativeResult = await supplierService.CreateSalesRepresentative(userId, supplierId, request.ToCreateSalesRepresentativeModelDto());

        return createdSalesRepresentativeResult.IsSuccess
            ? Ok(createdSalesRepresentativeResult.Value.ToSalesRepresentativeResponseWebDto())
            : createdSalesRepresentativeResult.Error.ToErrorResponse();
    }

    [HttpGet]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> ListSalesRepresentatives(Guid supplierId)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var salesRepresentativesResult = await supplierService.ListSalesRepresentatives(userId, supplierId);

        return salesRepresentativesResult.IsSuccess
            ? Ok(salesRepresentativesResult.Value.Select(salesRepresentative => salesRepresentative.ToSalesRepresentativeResponseWebDto()))
            : salesRepresentativesResult.Error.ToErrorResponse();
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> UpdateSalesRepresentative(Guid supplierId, Guid id, UpdateSalesRepresentativeRequestWebDto request)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var updatedSalesRepresentativeResult = await supplierService.UpdateSalesRepresentative(
            userId, supplierId, id, request.ToUpdateSalesRepresentativeModelDto());

        return updatedSalesRepresentativeResult.IsSuccess
            ? Ok(updatedSalesRepresentativeResult.Value.ToSalesRepresentativeResponseWebDto())
            : updatedSalesRepresentativeResult.Error.ToErrorResponse();
    }

    [HttpPut("{id:guid}/preferred-channel")]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> SetPreferredChannel(Guid supplierId, Guid id, SetPreferredChannelRequestWebDto request)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var updatedSalesRepresentativeResult = await supplierService.SetPreferredChannel(userId, supplierId, id, request.PreferredChannel);

        return updatedSalesRepresentativeResult.IsSuccess
            ? Ok(updatedSalesRepresentativeResult.Value.ToSalesRepresentativeResponseWebDto())
            : updatedSalesRepresentativeResult.Error.ToErrorResponse();
    }
}
