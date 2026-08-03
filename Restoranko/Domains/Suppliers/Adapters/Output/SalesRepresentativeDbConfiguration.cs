using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Restoranko.Domains.Suppliers.Domain.Models;

namespace Restoranko.Domains.Suppliers.Adapters.Output;

public sealed class SalesRepresentativeDbConfiguration : IEntityTypeConfiguration<SalesRepresentative>
{
    public void Configure(EntityTypeBuilder<SalesRepresentative> builder)
    {
        builder.ToTable("SalesRepresentatives");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.SupplierId)
            .IsRequired();

        builder.Property(r => r.FullName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(r => r.PhoneNumber)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(r => r.Email)
            .HasMaxLength(256);

        builder.Property(r => r.PreferredChannel)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(r => r.CreatedAt)
            .IsRequired();

        builder.HasOne<Supplier>()
            .WithMany()
            .HasForeignKey(r => r.SupplierId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
