using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Restoranko.Domains.Chains.Domain.Models;

namespace Restoranko.Domains.Chains.Adapters.Output;

public sealed class RestaurantChainDbConfiguration : IEntityTypeConfiguration<RestaurantChain>
{
    public void Configure(EntityTypeBuilder<RestaurantChain> builder)
    {
        builder.ToTable("RestaurantChains");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.LogoUrl)
            .HasMaxLength(1000);

        builder.Property(c => c.CreatedAt)
            .IsRequired();
    }
}
