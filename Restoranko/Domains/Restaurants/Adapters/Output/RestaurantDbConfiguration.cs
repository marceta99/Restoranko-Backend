using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Restoranko.Domains.Chains.Domain.Models;
using Restoranko.Domains.Restaurants.Domain.Models;

namespace Restoranko.Domains.Restaurants.Adapters.Output;

public sealed class RestaurantDbConfiguration : IEntityTypeConfiguration<Restaurant>
{
    public void Configure(EntityTypeBuilder<Restaurant> builder)
    {
        builder.ToTable("Restaurants");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.ChainId)
            .IsRequired();

        builder.HasOne<RestaurantChain>()
            .WithMany()
            .HasForeignKey(r => r.ChainId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(r => r.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.OwnsOne(r => r.Address, address =>
        {
            address.Property(a => a.Street).HasColumnName("Address_Street").IsRequired().HasMaxLength(200);
            address.Property(a => a.City).HasColumnName("Address_City").IsRequired().HasMaxLength(100);
            address.Property(a => a.PostalCode).HasColumnName("Address_PostalCode").IsRequired().HasMaxLength(20);
            address.Property(a => a.Country).HasColumnName("Address_Country").IsRequired().HasMaxLength(100);
        });

        builder.OwnsOne(r => r.DeliveryAddress, address =>
        {
            address.Property(a => a.Street).HasColumnName("DeliveryAddress_Street").IsRequired().HasMaxLength(200);
            address.Property(a => a.City).HasColumnName("DeliveryAddress_City").IsRequired().HasMaxLength(100);
            address.Property(a => a.PostalCode).HasColumnName("DeliveryAddress_PostalCode").IsRequired().HasMaxLength(20);
            address.Property(a => a.Country).HasColumnName("DeliveryAddress_Country").IsRequired().HasMaxLength(100);
        });

        builder.Property(restaurant => restaurant.PictureUrl)
            .HasMaxLength(1000);

        builder.Property(r => r.CreatedAt)
            .IsRequired();
    }
}
