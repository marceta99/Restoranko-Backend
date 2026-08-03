using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Restoranko.Domains.Products.Domain.Models;
using Restoranko.Domains.Suppliers.Domain.Models;

namespace Restoranko.Domains.Products.Adapters.Output;

public sealed class SupplierProductDbConfiguration : IEntityTypeConfiguration<SupplierProduct>
{
    public void Configure(EntityTypeBuilder<SupplierProduct> builder)
    {
        builder.ToTable("SupplierProducts");

        builder.HasKey(sp => sp.Id);

        builder.Property(sp => sp.SupplierId)
            .IsRequired();

        builder.Property(sp => sp.ProductId)
            .IsRequired();

        builder.Property(sp => sp.CurrentPrice)
            .HasColumnType("decimal(10,2)");

        builder.HasIndex(sp => new { sp.SupplierId, sp.ProductId }).IsUnique();

        builder.Property(sp => sp.CreatedAt)
            .IsRequired();

        builder.HasOne<Supplier>()
            .WithMany()
            .HasForeignKey(sp => sp.SupplierId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Product>()
            .WithMany()
            .HasForeignKey(sp => sp.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
