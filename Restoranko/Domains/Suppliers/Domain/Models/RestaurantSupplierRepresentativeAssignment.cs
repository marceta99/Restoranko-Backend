namespace Restoranko.Domains.Suppliers.Domain.Models;

public sealed class RestaurantSupplierRepresentativeAssignment
{
    public Guid Id { get; private set; }
    public Guid SupplierId { get; private set; }
    public Guid RestaurantId { get; private set; }
    public Guid SalesRepresentativeId { get; private set; }

    public RestaurantSupplierRepresentativeAssignment(Guid supplierId, Guid restaurantId, Guid salesRepresentativeId)
    {
        Id = Guid.CreateVersion7();
        SupplierId = supplierId;
        RestaurantId = restaurantId;
        SalesRepresentativeId = salesRepresentativeId;
    }

    public void ReassignRepresentative(Guid salesRepresentativeId)
    {
        SalesRepresentativeId = salesRepresentativeId;
    }
}
