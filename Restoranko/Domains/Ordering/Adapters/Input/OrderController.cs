using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restoranko.Domains.Ordering.Domain.DomainModelDtos;
using Restoranko.Domains.Ordering.Domain.Models;
using Restoranko.Domains.Ordering.Ports.Input;
using Restoranko.Domains.Ordering.Web.Mappers;
using Restoranko.Domains.Ordering.Web.WebDtos;
using Restoranko.Infrastructure.Web;

namespace Restoranko.Domains.Ordering.Adapters.Input;

[ApiController]
[Route("api/orders")]
public sealed class OrderController(IOrderService orderService) : ControllerBase
{
    [HttpGet("~/api/restaurants/{restaurantId:guid}/orders/offers")]
    [Authorize(Policy = "RestaurantUser")]
    public async Task<IActionResult> SearchOffers(Guid restaurantId, string? productName)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var offersResult = await orderService.SearchOffers(userId, restaurantId, productName);

        return offersResult.IsSuccess
            ? Ok(offersResult.Value.Select(offer => offer.ToSearchOfferResponseDto()))
            : offersResult.Error.ToErrorResponse();
    }

    [HttpGet("~/api/restaurants/{restaurantId:guid}/orders/cart")]
    [Authorize(Policy = "RestaurantUser")]
    public async Task<IActionResult> GetOrderCart(Guid restaurantId)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var cartResult = await orderService.GetOrderCart(userId, restaurantId);

        return cartResult.IsSuccess
            ? Ok(cartResult.Value.ToCartResponseDto())
            : cartResult.Error.ToErrorResponse();
    }

    [HttpPost("~/api/restaurants/{restaurantId:guid}/orders/items")]
    [Authorize(Policy = "RestaurantUser")]
    public async Task<IActionResult> AddItemToOrderCart(Guid restaurantId, AddCartItemRequestDto request)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var orderResult = await orderService.AddItemToOrderCart(userId, restaurantId, request.ToAddItemToDraftModelDto());

        return orderResult.IsSuccess
            ? Ok(orderResult.Value.ToCartResponseDto())
            : orderResult.Error.ToErrorResponse();
    }

    [HttpPut("~/api/restaurants/{restaurantId:guid}/orders/items/{cartItemId:guid}")]
    [Authorize(Policy = "RestaurantUser")]
    public async Task<IActionResult> UpdateOrderCartItemQuantity(Guid restaurantId, Guid cartItemId, UpdateCartItemQuantityRequestDto request)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var cartResult = await orderService.UpdateOrderCartItemQuantity(userId, restaurantId, cartItemId, request.Quantity);

        return cartResult.IsSuccess
            ? Ok(cartResult.Value.ToCartResponseDto())
            : cartResult.Error.ToErrorResponse();
    }

    [HttpDelete("~/api/restaurants/{restaurantId:guid}/orders/items/{cartItemId:guid}")]
    [Authorize(Policy = "RestaurantUser")]
    public async Task<IActionResult> RemoveOrderCartItem(Guid restaurantId, Guid cartItemId)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var cartResult = await orderService.RemoveOrderCartItem(userId, restaurantId, cartItemId);

        return cartResult.IsSuccess
            ? Ok(cartResult.Value.ToCartResponseDto())
            : cartResult.Error.ToErrorResponse();
    }

    [HttpPut("~/api/restaurants/{restaurantId:guid}/orders/suppliers/{supplierId:guid}/note")]
    [Authorize(Policy = "RestaurantUser")]
    public async Task<IActionResult> SetNoteToSupplier(Guid restaurantId, Guid supplierId, SetSupplierNoteRequestDto request)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var cartResult = await orderService.SetNoteToSupplier(userId, restaurantId, supplierId, request.Note);

        return cartResult.IsSuccess
            ? Ok(cartResult.Value.ToCartResponseDto())
            : cartResult.Error.ToErrorResponse();
    }

    [HttpPost("~/api/restaurants/{restaurantId:guid}/orders/place")]
    [Authorize(Policy = "RestaurantUser")]
    public async Task<IActionResult> PlaceOrder(Guid restaurantId)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var placedOrderResult = await orderService.PlaceOrder(userId, restaurantId);

        return placedOrderResult.IsSuccess
            ? Ok(placedOrderResult.Value.ToPlacedOrderResponseDto())
            : placedOrderResult.Error.ToErrorResponse();
    }

    [HttpGet("~/api/restaurants/{restaurantId:guid}/orders/history")]
    [Authorize(Policy = "RestaurantUser")]
    public async Task<IActionResult> GetOrderHistory(
        Guid restaurantId,
        DateOnly? fromDate,
        DateOnly? toDate,
        Guid? supplierId,
        DeliveryStatus? status,
        decimal? minPrice,
        decimal? maxPrice)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var filter = new OrderHistoryFilterModelDto(fromDate, toDate, supplierId, status, minPrice, maxPrice);
        var historyResult = await orderService.GetOrderHistory(userId, restaurantId, filter);

        return historyResult.IsSuccess
            ? Ok(historyResult.Value.Select(order => order.ToPlacedOrderResponseDto()))
            : historyResult.Error.ToErrorResponse();
    }

    [HttpGet("history")]
    [Authorize(Policy = "RestaurantUser")]
    public async Task<IActionResult> GetChainOrderHistory(
        Guid? restaurantId,
        Guid? supplierId,
        DateOnly? fromDate,
        DateOnly? toDate,
        DeliveryStatus? status,
        int page = 1)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var filter = new ChainOrderHistoryFilterModelDto(restaurantId, supplierId, fromDate, toDate, status, page);
        var historyResult = await orderService.GetChainOrderHistory(userId, filter);

        return historyResult.IsSuccess
            ? Ok(historyResult.Value.ToChainOrderHistoryResponseDto())
            : historyResult.Error.ToErrorResponse();
    }

    [HttpPut("~/api/restaurants/{restaurantId:guid}/orders/{orderId:guid}/suppliers/{supplierId:guid}/delivery-status")]
    [Authorize(Policy = "RestaurantUser")]
    public async Task<IActionResult> UpdateDeliveryStatus(
        Guid restaurantId, Guid orderId, Guid supplierId, UpdateDeliveryStatusRequestDto request)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var markedResult = await orderService.MarkSupplierOrderDeliveryStatus(
            userId, restaurantId, orderId, supplierId, request.DeliveryOutcome, request.DeliveryNote);

        return markedResult.IsSuccess
            ? Ok(markedResult.Value.ToPlacedOrderResponseDto())
            : markedResult.Error.ToErrorResponse();
    }
}
