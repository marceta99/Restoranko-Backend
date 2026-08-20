using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Restoranko.Domains.Chains.Domain.Models;
using Restoranko.Domains.User.Domain.Models;

namespace Restoranko.Domains.User.Adapters.Output;

public sealed class RestaurantUserDbConfiguration : IEntityTypeConfiguration<RestaurantUser>
{
    public void Configure(EntityTypeBuilder<RestaurantUser> builder)
    {
        builder.ToTable("RestaurantUsers");

        builder.Property(u => u.ChainId)
            .IsRequired();

        builder.HasOne<RestaurantChain>()
            .WithMany()
            .HasForeignKey(u => u.ChainId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(u => u.IsProfileActivated)
            .IsRequired();

        builder.Property(u => u.PasswordSetupToken);

        builder.HasIndex(u => u.PasswordSetupToken).IsUnique();

        builder.Property(u => u.PasswordSetupTokenExpiresAt);

        builder.Property(u => u.PhoneNumber)
            .IsRequired()
            .HasMaxLength(30);
    }
}
