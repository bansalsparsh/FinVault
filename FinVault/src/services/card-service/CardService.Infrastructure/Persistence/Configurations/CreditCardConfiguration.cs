using CardService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CardService.Infrastructure.Persistence.Configurations;

public class CreditCardConfiguration : IEntityTypeConfiguration<CreditCard>
{
    public void Configure(EntityTypeBuilder<CreditCard> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.MaskedNumber)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(c => c.CardholderName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.CreditLimit)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(c => c.OutstandingBalance)
            .IsRequired()
            .HasColumnType("decimal(18,2)")
            .HasDefaultValue(0);

        builder.Property(c => c.IsDefault)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(c => c.IsVerified)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(c => c.IsDeleted)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(c => c.CreatedAt)
            .IsRequired();

        builder.HasOne<CardIssuer>()
            .WithMany()
            .HasForeignKey(c => c.IssuerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}