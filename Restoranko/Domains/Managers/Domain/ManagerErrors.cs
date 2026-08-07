using Restoranko.Shared;

namespace Restoranko.Domains.Managers.Domain;

public static class ManagerErrors
{
    public static Error CallerHasNoChain => Error.Unauthorized(
        ManagerErrorCodes.CallerHasNoChain,
        "The current user is not associated with a restaurant chain.");

    public static Error EmailAlreadyExists => Error.Conflict(
        ManagerErrorCodes.EmailAlreadyExists,
        "A user with this email already exists.");
}
