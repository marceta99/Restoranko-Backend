using Microsoft.EntityFrameworkCore;
using Restoranko.Domains.Chains.Domain.Models;

namespace Restoranko.Infrastructure.Persistence;

public sealed class RestorankoDbContext(DbContextOptions<RestorankoDbContext> options) : DbContext(options)
{
    public DbSet<RestaurantChain> RestaurantChains => Set<RestaurantChain>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RestorankoDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
