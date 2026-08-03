using Microsoft.EntityFrameworkCore;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Domains.Chains.Domain.Models;
using Restoranko.Domains.Restaurants.Domain.Models;

namespace Restoranko.Infrastructure.Persistence;

public sealed class RestorankoDbContext(DbContextOptions<RestorankoDbContext> options) : DbContext(options)
{
    public DbSet<RestaurantChain> RestaurantChains => Set<RestaurantChain>();
    public DbSet<Restaurant> Restaurants => Set<Restaurant>();
    public DbSet<User> Users => Set<User>();
    public DbSet<SuperAdmin> SuperAdmins => Set<SuperAdmin>();
    public DbSet<RestaurantAdmin> RestaurantAdmins => Set<RestaurantAdmin>();
    public DbSet<Manager> Managers => Set<Manager>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RestorankoDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
