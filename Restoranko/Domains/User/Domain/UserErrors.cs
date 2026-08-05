using Restoranko.Shared;

namespace Restoranko.Domains.User.Domain;

public static class UserErrors
{
    public static Error UserNotFound =>
        Error.NotFound(UserErrorCodes.UserNotFound, "User not found.");
}
