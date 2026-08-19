using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Restoranko.Domains.Messaging.Domain.Models;
using Restoranko.Domains.Suppliers.Domain.Models;

namespace Restoranko.Domains.Messaging.Adapters.Output;

public sealed class PriceReminderMessageDbConfiguration : IEntityTypeConfiguration<PriceReminderMessage>
{
    public void Configure(EntityTypeBuilder<PriceReminderMessage> builder)
    {
        builder.ToTable("PriceReminderMessages");

        builder.Property(priceReminderMessage => priceReminderMessage.RelatedSupplierId)
            .IsRequired();

        builder.Property(priceReminderMessage => priceReminderMessage.RelatedSalesRepresentativeId)
            .IsRequired();

        // Cascade, consistent with Supplier's other direct children (SalesRepresentative,
        // SupplierProduct): this log entry is meaningless without the supplier it's about.
        builder.HasOne<Supplier>()
            .WithMany()
            .HasForeignKey(priceReminderMessage => priceReminderMessage.RelatedSupplierId)
            .OnDelete(DeleteBehavior.Cascade);

        // Restrict, not Cascade - consistent with SupplierOrder.SalesRepresentativeId: this is
        // real reminder history that shouldn't silently disappear if the rep is later deleted.
        builder.HasOne(priceReminderMessage => priceReminderMessage.RelatedSalesRepresentative)
            .WithMany()
            .HasForeignKey(priceReminderMessage => priceReminderMessage.RelatedSalesRepresentativeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
