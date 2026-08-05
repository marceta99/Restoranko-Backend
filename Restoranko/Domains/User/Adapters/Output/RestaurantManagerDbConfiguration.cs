using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Restoranko.Domains.User.Domain.Models;

namespace Restoranko.Domains.User.Adapters.Output;

public sealed class RestaurantManagerDbConfiguration : IEntityTypeConfiguration<RestaurantManager>
{
    public void Configure(EntityTypeBuilder<RestaurantManager> builder)
    {
        builder.ToTable("RestaurantManagers");

        builder.Property(m => m.ManagerType)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(m => m.PhoneNumber)
            .IsRequired()
            .HasMaxLength(30);
    }
}
