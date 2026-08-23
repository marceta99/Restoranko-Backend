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

        builder.HasKey(order => order.Id);

        builder.Property(order => order.RestaurantId)
            .IsRequired();

        builder.Property(order => order.CreatedByUserId)
            .IsRequired();

        builder.Property(order => order.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(order => order.CreatedAt)
            .IsRequired();

        builder.HasIndex(order => new { order.RestaurantId, order.CreatedByUserId, order.Status });

        builder.HasOne(order => order.Restaurant)
            .WithMany()
            .HasForeignKey(order => order.RestaurantId)
            .OnDelete(DeleteBehavior.Cascade);

        // Restrict, not Cascade/SetNull: CreatedByUserId is required (can't SetNull), and order
        // history shouldn't silently disappear if a manager account is later deleted.
        builder.HasOne<UserEntity>()
            .WithMany()
            .HasForeignKey(order => order.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
