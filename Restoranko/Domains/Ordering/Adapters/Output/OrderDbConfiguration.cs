using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Restoranko.Domains.Ordering.Domain.Models;
using Restoranko.Domains.Restaurants.Domain.Models;
using UserEntity = Restoranko.Domains.User.Domain.Models.User;

namespace Restoranko.Domains.Ordering.Adapters.Output;

public sealed class OrderDbConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");

        builder.HasKey(o => o.Id);

        builder.Property(o => o.RestaurantId)
            .IsRequired();

        builder.Property(o => o.CreatedByUserId)
            .IsRequired();

        builder.Property(o => o.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(o => o.CreatedAt)
            .IsRequired();

        builder.HasOne<Restaurant>()
            .WithMany()
            .HasForeignKey(o => o.RestaurantId)
            .OnDelete(DeleteBehavior.Cascade);

        // Restrict, not Cascade/SetNull: CreatedByUserId is required (can't SetNull), and order
        // history shouldn't silently disappear if a manager account is later deleted.
        builder.HasOne<UserEntity>()
            .WithMany()
            .HasForeignKey(o => o.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
