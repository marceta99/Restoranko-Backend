using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Domains.Chains.Domain.Models;

namespace Restoranko.Domains.User.Adapters.Output;

public sealed class RestaurantAdminDbConfiguration : IEntityTypeConfiguration<RestaurantAdmin>
{
    public void Configure(EntityTypeBuilder<RestaurantAdmin> builder)
    {
        builder.ToTable("RestaurantAdmins");

        builder.Property(a => a.ChainId)
            .IsRequired();

        builder.HasOne<RestaurantChain>()
            .WithMany()
            .HasForeignKey(a => a.ChainId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
