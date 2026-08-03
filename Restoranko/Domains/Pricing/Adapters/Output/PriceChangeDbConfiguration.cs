using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Restoranko.Domains.Pricing.Domain.Models;
using Restoranko.Domains.Products.Domain.Models;
using UserEntity = Restoranko.Domains.User.Domain.Models.User;

namespace Restoranko.Domains.Pricing.Adapters.Output;

public sealed class PriceChangeDbConfiguration : IEntityTypeConfiguration<PriceChange>
{
    public void Configure(EntityTypeBuilder<PriceChange> builder)
    {
        builder.ToTable("PriceChanges");

        builder.HasKey(pc => pc.Id);

        builder.Property(pc => pc.SupplierProductId)
            .IsRequired();

        builder.Property(pc => pc.OldPrice)
            .HasColumnType("decimal(10,2)");

        builder.Property(pc => pc.NewPrice)
            .IsRequired()
            .HasColumnType("decimal(10,2)");

        builder.Property(pc => pc.ChangedAt)
            .IsRequired();

        builder.Property(pc => pc.Source)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.HasOne<SupplierProduct>()
            .WithMany()
            .HasForeignKey(pc => pc.SupplierProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<UserEntity>()
            .WithMany()
            .HasForeignKey(pc => pc.ChangedByUserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
