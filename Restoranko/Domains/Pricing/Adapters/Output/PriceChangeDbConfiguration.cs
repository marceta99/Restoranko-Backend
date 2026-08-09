using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Restoranko.Domains.Pricing.Domain.Models;
using Restoranko.Domains.SupplierProducts.Domain.Models;
using UserEntity = Restoranko.Domains.User.Domain.Models.User;

namespace Restoranko.Domains.Pricing.Adapters.Output;

public sealed class PriceChangeDbConfiguration : IEntityTypeConfiguration<PriceChange>
{
    public void Configure(EntityTypeBuilder<PriceChange> builder)
    {
        builder.ToTable("PriceChanges");

        builder.HasKey(priceChange => priceChange.Id);

        builder.Property(priceChange => priceChange.SupplierProductId)
            .IsRequired();

        builder.Property(priceChange => priceChange.OldPrice)
            .HasColumnType("decimal(10,2)");

        builder.Property(priceChange => priceChange.NewPrice)
            .IsRequired()
            .HasColumnType("decimal(10,2)");

        builder.Property(priceChange => priceChange.ChangedAt)
            .IsRequired();

        builder.Property(priceChange => priceChange.Source)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.HasOne<SupplierProduct>()
            .WithMany()
            .HasForeignKey(priceChange => priceChange.SupplierProductId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<UserEntity>()
            .WithMany()
            .HasForeignKey(priceChange => priceChange.ChangedByUserId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
