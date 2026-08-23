namespace Restoranko.Domains.Ordering.Domain;

public static class OrderErrorCodes
{
    public const string RestaurantUserNotFound = "RESTAURANT_USER_NOT_FOUND";
    public const string RestaurantNotFound = "RESTAURANT_NOT_FOUND";
    public const string RestaurantAccessDenied = "RESTAURANT_ACCESS_DENIED";
    public const string SupplierProductNotOrderable = "SUPPLIER_PRODUCT_NOT_ORDERABLE";
    public const string SupplierNotAcceptingOrders = "SUPPLIER_NOT_ACCEPTING_ORDERS";
    public const string NoRepresentativeAssigned = "NO_REPRESENTATIVE_ASSIGNED";
    public const string CartItemNotFound = "CART_ITEM_NOT_FOUND";
    public const string CartSupplierGroupNotFound = "CART_SUPPLIER_GROUP_NOT_FOUND";
    public const string CartIsEmpty = "CART_IS_EMPTY";
    public const string OrderNotDraft = "ORDER_NOT_DRAFT";
    public const string OrderNotFound = "ORDER_NOT_FOUND";
    public const string SupplierNotInOrder = "SUPPLIER_NOT_IN_ORDER";
    public const string DeliveryNoteRequiredForPartialReceipt = "DELIVERY_NOTE_REQUIRED_FOR_PARTIAL_RECEIPT";
    public const string DeliveryNoteRequiredForNotDelivered = "DELIVERY_NOTE_REQUIRED_FOR_NOT_DELIVERED";
}
