using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Restoranko.Domains.SupplierProducts.Domain.Models;

namespace Restoranko.Domains.SupplierProducts.Adapters.Output;

public sealed class SupplierProductDbConfiguration : IEntityTypeConfiguration<SupplierProduct>
{
    public void Configure(EntityTypeBuilder<SupplierProduct> builder)
    {
        builder.ToTable("SupplierProducts");

        builder.HasKey(supplierProduct => supplierProduct.Id);

        builder.Property(supplierProduct => supplierProduct.SupplierId)
            .IsRequired();

        builder.Property(supplierProduct => supplierProduct.ProductId)
            .IsRequired();

        builder.Property(supplierProduct => supplierProduct.CurrentPrice)
            .HasColumnType("decimal(10,2)");

        builder.HasIndex(supplierProduct => new { supplierProduct.SupplierId, supplierProduct.ProductId }).IsUnique();

        builder.Property(supplierProduct => supplierProduct.CreatedAt)
            .IsRequired();

        builder.HasOne(supplierProduct => supplierProduct.Supplier)
            .WithMany()
            .HasForeignKey(supplierProduct => supplierProduct.SupplierId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(supplierProduct => supplierProduct.Product)
            .WithMany()
            .HasForeignKey(supplierProduct => supplierProduct.ProductId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
