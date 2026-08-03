using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Restoranko.Domains.Chains.Domain.Models;
using Restoranko.Domains.Suppliers.Domain.Models;

namespace Restoranko.Domains.Suppliers.Adapters.Output;

public sealed class SupplierDbConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.ToTable("Suppliers");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.ChainId)
            .IsRequired();

        builder.Property(s => s.CompanyName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(s => s.Category)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(s => s.IsAllDay)
            .IsRequired();

        builder.OwnsOne(s => s.PriceReminderSchedule, schedule =>
        {
            schedule.Property(p => p.RemindersEnabled)
                .HasColumnName("RemindersEnabled")
                .IsRequired();

            schedule.Property(p => p.Frequency)
                .HasColumnName("ReminderFrequency")
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            schedule.Property(p => p.DayOfWeek)
                .HasColumnName("ReminderDayOfWeek")
                .HasConversion<string>()
                .HasMaxLength(20);

            schedule.Property(p => p.DayOfMonth)
                .HasColumnName("ReminderDayOfMonth");

            schedule.Property(p => p.TimeOfDay)
                .HasColumnName("ReminderTimeOfDay")
                .IsRequired();
        });

        builder.Property(s => s.PriceUpdateToken)
            .IsRequired();

        builder.HasIndex(s => s.PriceUpdateToken).IsUnique();

        builder.Property(s => s.CreatedAt)
            .IsRequired();

        builder.HasOne<RestaurantChain>()
            .WithMany()
            .HasForeignKey(s => s.ChainId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
