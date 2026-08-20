using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Restoranko.Domains.Managers.Domain.Models;
using Restoranko.Domains.Restaurants.Domain.Models;
using Restoranko.Domains.User.Domain.Models;

namespace Restoranko.Domains.Managers.Adapters.Output;

public sealed class RestaurantManagerAssignmentDbConfiguration : IEntityTypeConfiguration<RestaurantManagerAssignment>
{
    public void Configure(EntityTypeBuilder<RestaurantManagerAssignment> builder)
    {
        builder.ToTable("RestaurantManagerAssignments");

        builder.HasKey(assignment => assignment.Id);

        builder.Property(assignment => assignment.ManagerId)
            .IsRequired();

        builder.Property(assignment => assignment.RestaurantId)
            .IsRequired();

        builder.HasIndex(assignment => new { assignment.ManagerId, assignment.RestaurantId }).IsUnique();

        builder.HasOne<RestaurantManager>()
            .WithMany()
            .HasForeignKey(assignment => assignment.ManagerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(assignment => assignment.Restaurant)
            .WithMany()
            .HasForeignKey(assignment => assignment.RestaurantId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
