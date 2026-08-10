using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Restoranko.Domains.Ordering.Domain.Models;
using Restoranko.Domains.Suppliers.Domain.Models;

namespace Restoranko.Domains.Ordering.Adapters.Output;

public sealed class SupplierOrderDbConfiguration : IEntityTypeConfiguration<SupplierOrder>
{
    public void Configure(EntityTypeBuilder<SupplierOrder> builder)
    {
        builder.ToTable("SupplierOrders");

        builder.HasKey(supplierOrder => supplierOrder.Id);

        builder.Property(supplierOrder => supplierOrder.OrderId)
            .IsRequired();

        builder.Property(supplierOrder => supplierOrder.SupplierId)
            .IsRequired();

        builder.Property(supplierOrder => supplierOrder.SalesRepresentativeId)
            .IsRequired();

        builder.Property(supplierOrder => supplierOrder.NoteToSupplier)
            .HasMaxLength(1000);

        builder.Property(supplierOrder => supplierOrder.DeliveryStatus)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(supplierOrder => supplierOrder.DeliveryNote)
            .HasMaxLength(1000);

        builder.Property(supplierOrder => supplierOrder.Channel)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(supplierOrder => supplierOrder.CreatedAt)
            .IsRequired();

        builder.HasOne<Order>()
            .WithMany(order => order.SupplierOrders)
            .HasForeignKey(supplierOrder => supplierOrder.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(supplierOrder => supplierOrder.Supplier)
            .WithMany()
            .HasForeignKey(supplierOrder => supplierOrder.SupplierId)
            .OnDelete(DeleteBehavior.Cascade);

        // Restrict, not Cascade: required field, and a SupplierOrder is real order history that
        // shouldn't silently disappear if the sales rep who received it is later deleted.
        builder.HasOne<SalesRepresentative>()
            .WithMany()
            .HasForeignKey(supplierOrder => supplierOrder.SalesRepresentativeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
