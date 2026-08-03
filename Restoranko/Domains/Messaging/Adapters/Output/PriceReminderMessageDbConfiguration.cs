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

        builder.Property(m => m.RelatedSupplierId)
            .IsRequired();

        // Cascade, consistent with Supplier's other direct children (SalesRepresentative,
        // SupplierProduct): this log entry is meaningless without the supplier it's about.
        builder.HasOne<Supplier>()
            .WithMany()
            .HasForeignKey(m => m.RelatedSupplierId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
