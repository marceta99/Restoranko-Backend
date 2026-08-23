using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restoranko.Domains.Suppliers.Domain.Models;
using Restoranko.Domains.Suppliers.Ports.Input;
using Restoranko.Domains.Suppliers.Web.Mappers;
using Restoranko.Domains.Suppliers.Web.WebDtos;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Infrastructure.Web;

namespace Restoranko.Domains.Suppliers.Adapters.Input;

[ApiController]
[Route("api/suppliers")]
public sealed class SupplierController(ISupplierService supplierService) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> CreateSupplier(CreateSupplierRequestWebDto request)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var createdSupplierResult = await supplierService.CreateSupplier(userId, request.ToCreateSupplierModelDto());

        return createdSupplierResult.IsSuccess
            ? Ok(createdSupplierResult.Value.ToCreatedSupplierResponseWebDto())
            : createdSupplierResult.Error.ToErrorResponse();
    }

    [HttpGet]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> ListSuppliers(string? search, SupplierCategory? category, bool? remindersEnabled)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var suppliersResult = await supplierService.ListSuppliers(userId, search, category, remindersEnabled);

        return suppliersResult.IsSuccess
            ? Ok(suppliersResult.Value.Select(supplier => supplier.ToSupplierResponseWebDto()))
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
            ? Ok(supplierDetailsResult.Value.ToSupplierResponseWebDto())
            : supplierDetailsResult.Error.ToErrorResponse();
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> UpdateSupplier(Guid id, UpdateSupplierRequestWebDto request)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var updatedSupplierResult = await supplierService.UpdateSupplier(userId, id, request.ToUpdateSupplierModelDto());

        return updatedSupplierResult.IsSuccess
            ? Ok(updatedSupplierResult.Value.ToSupplierResponseWebDto())
            : updatedSupplierResult.Error.ToErrorResponse();
    }

    [HttpPut("{supplierId:guid}/toggle-reminders")]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> ToggleReminders(Guid supplierId, ToggleRemindersRequestWebDto request)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var toggledSupplierResult = await supplierService.ToggleReminders(userId, supplierId, request.RemindersEnabled);

        return toggledSupplierResult.IsSuccess
            ? Ok(toggledSupplierResult.Value.ToSupplierResponseWebDto())
            : toggledSupplierResult.Error.ToErrorResponse();
    }

    [HttpPost("{supplierId:guid}/send-price-reminder")]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> SendPriceReminderNow(Guid supplierId)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var sendResult = await supplierService.SendPriceReminderNow(userId, supplierId);

        return sendResult.IsSuccess
            ? NoContent()
            : sendResult.Error.ToErrorResponse();
    }

    [HttpGet("{supplierId:guid}/price-reminders")]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> GetPriceReminderHistory(Guid supplierId)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var historyResult = await supplierService.GetPriceReminderHistory(userId, supplierId);

        return historyResult.IsSuccess
            ? Ok(historyResult.Value.Select(reminder => reminder.ToPriceReminderResponseWebDto()))
            : historyResult.Error.ToErrorResponse();
    }
}
