using Microsoft.EntityFrameworkCore;

namespace Restoranko.Infrastructure.Persistence;

public sealed class RestorankoDbContext(DbContextOptions<RestorankoDbContext> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RestorankoDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
