using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Restoranko.Domains.User.Domain.Models;

namespace Restoranko.Domains.User.Adapters.Output;

public sealed class RestaurantChainAdminDbConfiguration : IEntityTypeConfiguration<RestaurantChainAdmin>
{
    public void Configure(EntityTypeBuilder<RestaurantChainAdmin> builder)
    {
        builder.ToTable("RestaurantChainAdmins");

        builder.Property(admin => admin.PhoneNumber)
            .IsRequired()
            .HasMaxLength(30);
    }
}
