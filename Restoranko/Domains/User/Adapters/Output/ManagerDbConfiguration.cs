using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Restoranko.Domains.User.Domain.Models;
using Restoranko.Domains.Chains.Domain.Models;

namespace Restoranko.Domains.User.Adapters.Output;

public sealed class ManagerDbConfiguration : IEntityTypeConfiguration<Manager>
{
    public void Configure(EntityTypeBuilder<Manager> builder)
    {
        builder.ToTable("Managers");

        builder.Property(m => m.ChainId)
            .IsRequired();

        builder.Property(m => m.ManagerType)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(m => m.PhoneNumber)
            .IsRequired()
            .HasMaxLength(30);

        builder.HasOne<RestaurantChain>()
            .WithMany()
            .HasForeignKey(m => m.ChainId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
