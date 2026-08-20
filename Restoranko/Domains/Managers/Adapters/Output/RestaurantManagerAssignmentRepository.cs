using Microsoft.EntityFrameworkCore;
using Restoranko.Domains.Managers.Domain.Models;
using Restoranko.Domains.Managers.Ports.Output;
using Restoranko.Domains.Restaurants.Domain.Models;
using Restoranko.Infrastructure.Persistence;

namespace Restoranko.Domains.Managers.Adapters.Output;

public sealed class RestaurantManagerAssignmentRepository(RestorankoDbContext dbContext)
    : Repository<RestaurantManagerAssignment>(dbContext), IRestaurantManagerAssignmentRepository
{
    public async Task<IList<Restaurant>> GetAssignedRestaurants(Guid managerId) =>
        await DbSet
            .Where(assignment => assignment.ManagerId == managerId)
            .Select(assignment => assignment.Restaurant)
            .ToListAsync();
}
