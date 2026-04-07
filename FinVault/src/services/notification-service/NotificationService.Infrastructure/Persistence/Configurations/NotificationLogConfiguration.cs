using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NotificationService.Domain.Entities;

namespace NotificationService.Infrastructure.Persistence.Configurations;

public class NotificationLogConfiguration : IEntityTypeConfiguration<NotificationLog>
{
    public void Configure(EntityTypeBuilder<NotificationLog> builder)
    {
        builder.HasKey(n => n.Id);

        builder.Property(n => n.RecipientEmail)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(n => n.TemplateKey)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(n => n.Status)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(n => n.FailureReason)
            .HasMaxLength(300);

        builder.Property(n => n.CreatedAt)
            .IsRequired();
    }
}