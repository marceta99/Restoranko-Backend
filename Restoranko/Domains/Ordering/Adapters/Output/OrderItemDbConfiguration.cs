using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Restoranko.Domains.Ordering.Domain.Models;
using Restoranko.Domains.SupplierProducts.Domain.Models;

namespace Restoranko.Domains.Ordering.Adapters.Output;

public sealed class OrderItemDbConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("OrderItems");

        builder.HasKey(oi => oi.Id);

        builder.Property(oi => oi.SupplierOrderId)
            .IsRequired();

        builder.Property(oi => oi.Quantity)
            .IsRequired()
            .HasColumnType("decimal(10,2)");

        builder.Property(oi => oi.UnitPriceAtOrder)
            .IsRequired()
            .HasColumnType("decimal(10,2)");

        builder.Property(oi => oi.ProductNameSnapshot)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(oi => oi.UnitSnapshot)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(orderItem => orderItem.ProductPictureUrlSnapshot)
            .HasMaxLength(1000);

        builder.HasOne<SupplierOrder>()
            .WithMany(so => so.OrderItems)
            .HasForeignKey(oi => oi.SupplierOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        // SetNull, not Cascade/Restrict: the whole point of ProductNameSnapshot/UnitSnapshot is
        // that order history stays readable even after the catalog offer is deleted.
        builder.HasOne<SupplierProduct>()
            .WithMany()
            .HasForeignKey(oi => oi.SupplierProductId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
