using Restoranko.Shared;

namespace Restoranko.Domains.Chains.Domain;

public static class ChainErrors
{
    public static Error ChainNotFound =>
        Error.NotFound(ChainErrorCodes.ChainNotFound, "Chain not found.");

    public static Error AdminEmailAlreadyExists =>
        Error.Conflict(ChainErrorCodes.AdminEmailAlreadyExists, "A user with that email already exists.");

    public static Error AdminAlreadyActivated =>
        Error.Conflict(ChainErrorCodes.AdminAlreadyActivated, "This chain's admin has already activated their account.");
}
