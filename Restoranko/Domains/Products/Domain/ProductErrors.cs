using Restoranko.Shared;

namespace Restoranko.Domains.Products.Domain;

public static class ProductErrors
{
    public static Error RestaurantUserNotFound => Error.Unauthorized(
        ProductErrorCodes.RestaurantUserNotFound,
        "Restaurant user not found for the current caller.");

    public static Error ProductNameAlreadyExists => Error.Conflict(
        ProductErrorCodes.ProductNameAlreadyExists,
        "A product with this name already exists.");

    public static Error ProductNotFound => Error.NotFound(
        ProductErrorCodes.ProductNotFound,
        "Product not found.");
}
