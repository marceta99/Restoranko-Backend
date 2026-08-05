using Restoranko.Shared;

namespace Restoranko.Domains.Auth.Domain;

public static class AuthErrors
{
    public static Error InvalidCredentials =>
        Error.Unauthorized(AuthErrorCodes.InvalidCredentials, "Invalid email or password.");

    public static Error InvalidInviteToken =>
        Error.NotFound(AuthErrorCodes.InvalidInviteToken, "This invite link is invalid or has already been used.");

    public static Error InviteTokenExpired =>
        Error.Validation(AuthErrorCodes.InviteTokenExpired, "This invite link has expired.");
}
