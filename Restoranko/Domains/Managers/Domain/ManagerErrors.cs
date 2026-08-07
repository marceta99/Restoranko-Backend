using Restoranko.Shared;

namespace Restoranko.Domains.Managers.Domain;

public static class ManagerErrors
{
    public static Error RestaurantUserNotFound => Error.Unauthorized(
        ManagerErrorCodes.RestaurantUserNotFound,
        "Restaurant user not found for the current caller.");

    public static Error EmailAlreadyExists => Error.Conflict(
        ManagerErrorCodes.EmailAlreadyExists,
        "A user with this email already exists.");

    public static Error ManagerNotFound => Error.NotFound(
        ManagerErrorCodes.ManagerNotFound,
        "Manager not found.");

    public static Error RestaurantNotFound => Error.NotFound(
        ManagerErrorCodes.RestaurantNotFound,
        "Restaurant not found.");

    public static Error AlreadyAssigned => Error.Conflict(
        ManagerErrorCodes.AlreadyAssigned,
        "This manager is already assigned to this restaurant.");

    public static Error AssignmentNotFound => Error.NotFound(
        ManagerErrorCodes.AssignmentNotFound,
        "This manager is not assigned to this restaurant.");
}
