using Restoranko.Shared;

namespace Restoranko.Domains.Suppliers.Domain;

public static class SupplierErrors
{
    public static Error RestaurantUserNotFound => Error.Unauthorized(
        SupplierErrorCodes.RestaurantUserNotFound,
        "Restaurant user not found for the current caller.");

    public static Error SupplierNotFound => Error.NotFound(
        SupplierErrorCodes.SupplierNotFound,
        "Supplier not found.");

    public static Error SalesRepresentativeNotFound => Error.NotFound(
        SupplierErrorCodes.SalesRepresentativeNotFound,
        "Sales representative not found.");
}
