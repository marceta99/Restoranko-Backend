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

        builder.HasKey(so => so.Id);

        builder.Property(so => so.OrderId)
            .IsRequired();

        builder.Property(so => so.SupplierId)
            .IsRequired();

        builder.Property(so => so.SalesRepresentativeId)
            .IsRequired();

        builder.Property(so => so.NoteToSupplier)
            .HasMaxLength(1000);

        builder.Property(so => so.DeliveryStatus)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(so => so.DeliveryNote)
            .HasMaxLength(1000);

        builder.Property(so => so.Channel)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(so => so.CreatedAt)
            .IsRequired();

        builder.HasOne<Order>()
            .WithMany(o => o.SupplierOrders)
            .HasForeignKey(so => so.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Supplier>()
            .WithMany()
            .HasForeignKey(so => so.SupplierId)
            .OnDelete(DeleteBehavior.Cascade);

        // Restrict, not Cascade: required field, and a SupplierOrder is real order history that
        // shouldn't silently disappear if the sales rep who received it is later deleted.
        builder.HasOne<SalesRepresentative>()
            .WithMany()
            .HasForeignKey(so => so.SalesRepresentativeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
