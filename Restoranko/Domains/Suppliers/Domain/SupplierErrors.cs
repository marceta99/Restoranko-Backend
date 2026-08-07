using Restoranko.Shared;

namespace Restoranko.Domains.Suppliers.Domain;

public static class SupplierErrors
{
    public static Error CallerHasNoChain => Error.Unauthorized(
        SupplierErrorCodes.CallerHasNoChain,
        "The current user is not associated with a restaurant chain.");
}
