using Microsoft.EntityFrameworkCore;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Domains.Chains.Domain.Models;
using Restoranko.Domains.Restaurants.Domain.Models;
using Restoranko.Domains.Messaging.Domain.Models;
using Restoranko.Domains.Ordering.Domain.Models;
using Restoranko.Domains.Pricing.Domain.Models;
using Restoranko.Domains.Products.Domain.Models;
using Restoranko.Domains.SupplierProducts.Domain.Models;
using Restoranko.Domains.Suppliers.Domain.Models;

namespace Restoranko.Infrastructure.Persistence;

public sealed class RestorankoDbContext(DbContextOptions<RestorankoDbContext> options) : DbContext(options)
{
    public DbSet<RestaurantChain> RestaurantChains => Set<RestaurantChain>();
    public DbSet<Restaurant> Restaurants => Set<Restaurant>();
    public DbSet<User> Users => Set<User>();
    public DbSet<SuperAdmin> SuperAdmins => Set<SuperAdmin>();
    public DbSet<RestaurantUser> RestaurantUsers => Set<RestaurantUser>();
    public DbSet<RestaurantChainAdmin> RestaurantChainAdmins => Set<RestaurantChainAdmin>();
    public DbSet<RestaurantManager> RestaurantManagers => Set<RestaurantManager>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<SalesRepresentative> SalesRepresentatives => Set<SalesRepresentative>();
    public DbSet<RestaurantSupplierRepresentativeAssignment> RestaurantSupplierRepresentativeAssignments
        => Set<RestaurantSupplierRepresentativeAssignment>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<SupplierProduct> SupplierProducts => Set<SupplierProduct>();
    public DbSet<PriceChange> PriceChanges => Set<PriceChange>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<SupplierOrder> SupplierOrders => Set<SupplierOrder>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<OutboundMessage> OutboundMessages => Set<OutboundMessage>();
    public DbSet<PriceReminderMessage> PriceReminderMessages => Set<PriceReminderMessage>();
    public DbSet<OrderMessage> OrderMessages => Set<OrderMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RestorankoDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
