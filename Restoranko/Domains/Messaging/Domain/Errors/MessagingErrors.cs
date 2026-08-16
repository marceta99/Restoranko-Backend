using Restoranko.Shared;

namespace Restoranko.Domains.Messaging.Domain.Errors;

public static class MessagingErrors
{
    // Both of these represent a broken invariant elsewhere (a SupplierOrder referencing a
    // SalesRepresentative that no longer exists, or one with Channel.Email but no Email) rather
    // than a normal caller mistake - still surfaced as a Result, not thrown, so a failed send
    // for one supplier doesn't crash the whole place-order request.
    public static Error SalesRepresentativeNotFound => Error.Unexpected(
        MessagingErrorCodes.SalesRepresentativeNotFound,
        "The sales representative for this supplier order no longer exists.");

    public static Error SalesRepresentativeMissingEmail => Error.Unexpected(
        MessagingErrorCodes.SalesRepresentativeMissingEmail,
        "The sales representative's preferred channel is Email, but no email address is set.");
}
