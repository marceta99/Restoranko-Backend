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

    public static Error RestaurantNotFound => Error.NotFound(
        SupplierErrorCodes.RestaurantNotFound,
        "Restaurant not found.");

    public static Error RepresentativeAlreadyAssignedToRestaurant => Error.Conflict(
        SupplierErrorCodes.RepresentativeAlreadyAssignedToRestaurant,
        "This sales representative is already assigned to this restaurant.");

    public static Error RepresentativeRequired => Error.Validation(
        SupplierErrorCodes.RepresentativeRequired,
        "At least one sales representative is required.");

    public static Error EmailRequiredForEmailChannel => Error.Validation(
        SupplierErrorCodes.EmailRequiredForEmailChannel,
        "An email address is required when the preferred channel is Email.");
}
