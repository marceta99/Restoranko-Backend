using Restoranko.Shared;

namespace Restoranko.Domains.Pricing.Domain;

public static class PricingErrors
{
    public static Error RestaurantUserNotFound => Error.Unauthorized(
        PricingErrorCodes.RestaurantUserNotFound,
        "Restaurant user not found for the current caller.");

    public static Error SupplierNotFound => Error.NotFound(
        PricingErrorCodes.SupplierNotFound,
        "Supplier not found.");

    public static Error SupplierProductNotFound => Error.NotFound(
        PricingErrorCodes.SupplierProductNotFound,
        "This product is not linked to this supplier.");

    public static Error InvalidPriceToken => Error.NotFound(
        PricingErrorCodes.InvalidPriceToken,
        "This price update link is invalid or has expired.");
}
