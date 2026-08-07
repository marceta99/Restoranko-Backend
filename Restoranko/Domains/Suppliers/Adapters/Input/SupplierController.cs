using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restoranko.Domains.Suppliers.Dtos;
using Restoranko.Domains.Suppliers.Mappers;
using Restoranko.Domains.Suppliers.Ports.Input;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Infrastructure.Web;

namespace Restoranko.Domains.Suppliers.Adapters.Input;

[ApiController]
[Route("api/suppliers")]
public sealed class SupplierController(ISupplierService supplierService) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> CreateSupplier(CreateSupplierRequestDto request)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var priceReminderSchedule = request.PriceReminderSchedule.ToPriceReminderSchedule();

        var createdSupplierResult = await supplierService.CreateSupplier(
            userId,
            request.CompanyName,
            request.Category,
            request.IsAllDay,
            request.OrderCutoffTime,
            priceReminderSchedule);

        return createdSupplierResult.IsSuccess
            ? Ok(createdSupplierResult.Value)
            : createdSupplierResult.Error.ToErrorResponse();
    }

    [HttpGet]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> ListSuppliers()
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var suppliersResult = await supplierService.ListSuppliers(userId);

        return suppliersResult.IsSuccess
            ? Ok(suppliersResult.Value)
            : suppliersResult.Error.ToErrorResponse();
    }

    [HttpGet("{id:guid}")]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> GetSupplierDetails(Guid id)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var supplierDetailsResult = await supplierService.GetSupplierDetails(userId, id);

        return supplierDetailsResult.IsSuccess
            ? Ok(supplierDetailsResult.Value)
            : supplierDetailsResult.Error.ToErrorResponse();
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> UpdateSupplier(Guid id, UpdateSupplierRequestDto request)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var priceReminderSchedule = request.PriceReminderSchedule.ToPriceReminderSchedule();

        var updatedSupplierResult = await supplierService.UpdateSupplier(
            userId,
            id,
            request.CompanyName,
            request.Category,
            request.IsAllDay,
            request.OrderCutoffTime,
            priceReminderSchedule);

        return updatedSupplierResult.IsSuccess
            ? Ok(updatedSupplierResult.Value)
            : updatedSupplierResult.Error.ToErrorResponse();
    }
}
