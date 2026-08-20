using Restoranko.Domains.Managers.Domain.Models;
using Restoranko.Domains.Restaurants.Domain.Models;
using Restoranko.Infrastructure.Persistence;

namespace Restoranko.Domains.Managers.Ports.Output;

public interface IRestaurantManagerAssignmentRepository : IRepository<RestaurantManagerAssignment>
{
    Task<IList<Restaurant>> GetAssignedRestaurants(Guid managerId);
}
