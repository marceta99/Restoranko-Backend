namespace Restoranko.Domains.Suppliers.Domain;

public static class SupplierErrorCodes
{
    public const string RestaurantUserNotFound = "RESTAURANT_USER_NOT_FOUND";
    public const string SupplierNotFound = "SUPPLIER_NOT_FOUND";
    public const string SalesRepresentativeNotFound = "SALES_REPRESENTATIVE_NOT_FOUND";
    public const string RestaurantNotFound = "RESTAURANT_NOT_FOUND";
    public const string RepresentativeAlreadyAssignedToRestaurant = "REPRESENTATIVE_ALREADY_ASSIGNED_TO_RESTAURANT";
    public const string RepresentativeRequired = "REPRESENTATIVE_REQUIRED";
    public const string EmailRequiredForEmailChannel = "EMAIL_REQUIRED_FOR_EMAIL_CHANNEL";
}
