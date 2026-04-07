using BillingService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BillingService.Infrastructure.Persistence.Configurations;

public class RewardAccountConfiguration : IEntityTypeConfiguration<RewardAccount>
{
    public void Configure(EntityTypeBuilder<RewardAccount> builder)
    {
        builder.HasKey(r => r.Id);

        builder.HasIndex(r => r.UserId)
            .IsUnique();

        builder.Property(r => r.AvailablePoints)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(r => r.TotalEarned)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(r => r.CreatedAt)
            .IsRequired();

        builder.HasOne<RewardTier>()
            .WithMany()
            .HasForeignKey(r => r.TierId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}