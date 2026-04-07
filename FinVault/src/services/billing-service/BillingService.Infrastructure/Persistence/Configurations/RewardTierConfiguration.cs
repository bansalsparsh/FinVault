using BillingService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BillingService.Infrastructure.Persistence.Configurations;

public class RewardTierConfiguration : IEntityTypeConfiguration<RewardTier>
{
    public void Configure(EntityTypeBuilder<RewardTier> builder)
    {
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Name)
            .IsRequired()
            .HasMaxLength(20);

        builder.HasIndex(r => r.Name)
            .IsUnique();

        builder.Property(r => r.CashbackPercent)
            .IsRequired()
            .HasColumnType("decimal(4,2)");

        builder.Property(r => r.CreatedAt)
            .IsRequired();

        builder.HasData(
            new { Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), Name = "Silver", MinPoints = 0, CashbackPercent = 0.50m, CreatedAt = new DateTimeOffset(2024, 1, 1, 0, 0, 0, TimeSpan.Zero) },
            new { Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), Name = "Gold", MinPoints = 1000, CashbackPercent = 1.00m, CreatedAt = new DateTimeOffset(2024, 1, 1, 0, 0, 0, TimeSpan.Zero) },
            new { Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"), Name = "Platinum", MinPoints = 5000, CashbackPercent = 2.00m, CreatedAt = new DateTimeOffset(2024, 1, 1, 0, 0, 0, TimeSpan.Zero) }
        );
    }
}