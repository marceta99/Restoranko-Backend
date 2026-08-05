using Restoranko.Shared;

namespace Restoranko.Domains.Chains.Domain;

public static class ChainErrors
{
    public static Error ChainNotFound =>
        Error.NotFound(ChainErrorCodes.ChainNotFound, "Chain not found.");
}
