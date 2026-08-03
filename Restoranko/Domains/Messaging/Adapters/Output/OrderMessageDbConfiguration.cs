using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Restoranko.Domains.Messaging.Domain.Models;
using Restoranko.Domains.Ordering.Domain.Models;

namespace Restoranko.Domains.Messaging.Adapters.Output;

public sealed class OrderMessageDbConfiguration : IEntityTypeConfiguration<OrderMessage>
{
    public void Configure(EntityTypeBuilder<OrderMessage> builder)
    {
        builder.ToTable("OrderMessages");

        builder.Property(m => m.RelatedSupplierOrderId)
            .IsRequired();

        // Cascade, consistent with SupplierOrder's other direct children (OrderItem): this log
        // entry is meaningless without the supplier order it's about.
        builder.HasOne<SupplierOrder>()
            .WithMany()
            .HasForeignKey(m => m.RelatedSupplierOrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
