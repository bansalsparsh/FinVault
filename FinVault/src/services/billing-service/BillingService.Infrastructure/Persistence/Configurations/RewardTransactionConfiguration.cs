using BillingService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BillingService.Infrastructure.Persistence.Configurations;

public class RewardTransactionConfiguration : IEntityTypeConfiguration<RewardTransaction>
{
    public void Configure(EntityTypeBuilder<RewardTransaction> builder)
    {
        builder.HasKey(r => r.Id);

        builder.Property(r => r.Type)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(r => r.Points)
            .IsRequired();

        builder.Property(r => r.Description)
            .HasMaxLength(200);

        builder.Property(r => r.CreatedAt)
            .IsRequired();

        builder.HasOne<RewardAccount>()
            .WithMany()
            .HasForeignKey(r => r.RewardAccountId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}