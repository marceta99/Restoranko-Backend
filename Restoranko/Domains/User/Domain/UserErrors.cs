using Restoranko.Shared;

namespace Restoranko.Domains.User.Domain;

public static class UserErrors
{
    public static Error UserNotFound =>
        Error.NotFound(UserErrorCodes.UserNotFound, "User not found.");

    public static Error PhoneNumberRequired =>
        Error.Validation(UserErrorCodes.PhoneNumberRequired, "Phone number is required.");
}
