using Restoranko.Shared;

namespace Restoranko.Domains.Chains.Domain;

public static class ChainErrors
{
    public static Error ChainNotFound =>
        Error.NotFound(ChainErrorCodes.ChainNotFound, "Chain not found.");

    public static Error AdminEmailAlreadyExists =>
        Error.Conflict(ChainErrorCodes.AdminEmailAlreadyExists, "A user with that email already exists.");

    public static Error InvalidLogoFileType =>
        Error.Validation(ChainErrorCodes.InvalidLogoFileType, "Logo must be a PNG or JPEG image.");

    public static Error LogoTooLarge =>
        Error.Validation(ChainErrorCodes.LogoTooLarge, "Logo must be smaller than 5MB.");

    public static Error AdminAlreadyActivated =>
        Error.Conflict(ChainErrorCodes.AdminAlreadyActivated, "This chain's admin has already activated their account.");
}
