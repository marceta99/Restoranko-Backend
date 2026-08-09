using Restoranko.Shared;

namespace Restoranko.Domains.SupplierProducts.Domain;

public static class SupplierProductErrors
{
    public static Error RestaurantUserNotFound => Error.Unauthorized(
        SupplierProductErrorCodes.RestaurantUserNotFound,
        "Restaurant user not found for the current caller.");

    public static Error ProductNotFound => Error.NotFound(
        SupplierProductErrorCodes.ProductNotFound,
        "Product not found.");

    public static Error SupplierNotFound => Error.NotFound(
        SupplierProductErrorCodes.SupplierNotFound,
        "Supplier not found.");

    public static Error SupplierProductAlreadyLinked => Error.Conflict(
        SupplierProductErrorCodes.SupplierProductAlreadyLinked,
        "This product is already linked to this supplier.");
}
