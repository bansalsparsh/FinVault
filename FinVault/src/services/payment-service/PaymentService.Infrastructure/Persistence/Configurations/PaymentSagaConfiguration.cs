using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PaymentService.Domain.Entities;

namespace PaymentService.Infrastructure.Persistence.Configurations;

public class PaymentSagaConfiguration : IEntityTypeConfiguration<PaymentSaga>
{
    public void Configure(EntityTypeBuilder<PaymentSaga> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.CurrentState)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(s => s.RiskScore)
            .HasColumnType("decimal(5,2)");

        builder.Property(s => s.CompensationReason)
            .HasMaxLength(300);

        builder.Property(s => s.CreatedAt)
            .IsRequired();
    }
}