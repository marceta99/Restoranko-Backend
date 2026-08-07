namespace Restoranko.Domains.Managers.Domain.Models;

public sealed class RestaurantManagerAssignment
{
    public Guid Id { get; private set; }
    public Guid ManagerId { get; private set; }
    public Guid RestaurantId { get; private set; }

    public RestaurantManagerAssignment(Guid managerId, Guid restaurantId)
    {
        Id = Guid.CreateVersion7();
        ManagerId = managerId;
        RestaurantId = restaurantId;
    }
}
