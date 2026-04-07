using IdentityService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IdentityService.Infrastructure.Persistence.Configurations;

public class OTPCodeConfiguration : IEntityTypeConfiguration<OTPCode>
{
    public void Configure(EntityTypeBuilder<OTPCode> builder)
    {
        builder.HasKey(o => o.Id);

        builder.Property(o => o.CodeHash)
            .IsRequired()
            .HasMaxLength(512);

        builder.Property(o => o.Purpose)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(o => o.IsUsed)
            .IsRequired()
            .HasDefaultValue(false);

        builder.Property(o => o.ExpiresAt)
            .IsRequired();

        builder.Property(o => o.CreatedAt)
            .IsRequired();

        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(o => o.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}