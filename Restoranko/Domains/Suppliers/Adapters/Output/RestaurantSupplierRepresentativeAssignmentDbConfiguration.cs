using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Restoranko.Domains.Restaurants.Domain.Models;
using Restoranko.Domains.Suppliers.Domain.Models;

namespace Restoranko.Domains.Suppliers.Adapters.Output;

public sealed class RestaurantSupplierRepresentativeAssignmentDbConfiguration
    : IEntityTypeConfiguration<RestaurantSupplierRepresentativeAssignment>
{
    public void Configure(EntityTypeBuilder<RestaurantSupplierRepresentativeAssignment> builder)
    {
        builder.ToTable("RestaurantSupplierRepresentativeAssignments");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.SupplierId)
            .IsRequired();

        builder.Property(x => x.RestaurantId)
            .IsRequired();

        builder.Property(x => x.SalesRepresentativeId)
            .IsRequired();

        builder.HasIndex(x => new { x.SupplierId, x.RestaurantId }).IsUnique();

        builder.HasOne<Supplier>()
            .WithMany()
            .HasForeignKey(x => x.SupplierId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Restaurant>()
            .WithMany()
            .HasForeignKey(x => x.RestaurantId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<SalesRepresentative>()
            .WithMany()
            .HasForeignKey(x => x.SalesRepresentativeId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
