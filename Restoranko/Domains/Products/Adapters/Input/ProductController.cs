using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restoranko.Domains.Products.Ports.Input;
using Restoranko.Domains.Products.Web.Mappers;
using Restoranko.Domains.Products.Web.WebDtos;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Infrastructure.Web;

namespace Restoranko.Domains.Products.Adapters.Input;

[ApiController]
[Route("api/products")]
public sealed class ProductController(IProductService productService) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> CreateProduct(CreateProductRequestWebDto request)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var createdProductResult = await productService.CreateProduct(userId, request.ToCreateProductModelDto());

        return createdProductResult.IsSuccess
            ? Ok(createdProductResult.Value.ToProductResponseWebDto())
            : createdProductResult.Error.ToErrorResponse();
    }

    [HttpGet]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> ListProducts(string? search)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var productsResult = await productService.ListProducts(userId, search);

        return productsResult.IsSuccess
            ? Ok(productsResult.Value.Select(product => product.ToProductResponseWebDto()))
            : productsResult.Error.ToErrorResponse();
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> UpdateProduct(Guid id, UpdateProductRequestWebDto request)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var updatedProductResult = await productService.UpdateProduct(userId, id, request.ToUpdateProductModelDto());

        return updatedProductResult.IsSuccess
            ? Ok(updatedProductResult.Value.ToProductResponseWebDto())
            : updatedProductResult.Error.ToErrorResponse();
    }

    [HttpPost("{productId:guid}/suppliers/{supplierId:guid}")]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> LinkSupplierProduct(Guid productId, Guid supplierId)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var linkResult = await productService.LinkSupplierProduct(userId, productId, supplierId);

        return linkResult.IsSuccess
            ? NoContent()
            : linkResult.Error.ToErrorResponse();
    }

    [HttpGet("{productId:guid}/suppliers-offers")]
    [Authorize(Policy = nameof(Role.RestaurantChainAdmin))]
    public async Task<IActionResult> ListOffersForProduct(Guid productId)
    {
        if (!User.TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var offersResult = await productService.ListSuppliersOffersForProduct(userId, productId);

        return offersResult.IsSuccess
            ? Ok(offersResult.Value.Select(offer => offer.ToSupplierOfferResponseWebDto()))
            : offersResult.Error.ToErrorResponse();
    }
}
