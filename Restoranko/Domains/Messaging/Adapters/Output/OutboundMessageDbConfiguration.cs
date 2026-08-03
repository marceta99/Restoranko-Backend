using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Restoranko.Domains.Messaging.Domain.Models;

namespace Restoranko.Domains.Messaging.Adapters.Output;

public sealed class OutboundMessageDbConfiguration : IEntityTypeConfiguration<OutboundMessage>
{
    public void Configure(EntityTypeBuilder<OutboundMessage> builder)
    {
        builder.ToTable("OutboundMessages");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Channel)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(m => m.ToAddress)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(m => m.Body)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(m => m.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(m => m.ProviderMessageId)
            .HasMaxLength(200);

        builder.Property(m => m.Error)
            .HasMaxLength(2000);

        builder.Property(m => m.CreatedAt)
            .IsRequired();
    }
}
