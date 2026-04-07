using Microsoft.EntityFrameworkCore;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Interfaces;

namespace NotificationService.Infrastructure.Persistence.Repositories;

public class EmailTemplateRepository(NotificationServiceDbContext context) : IEmailTemplateRepository
{
    public async Task<EmailTemplate?> GetByKeyAsync(string templateKey, CancellationToken ct = default)
        => await context.EmailTemplates
            .FirstOrDefaultAsync(e => e.TemplateKey == templateKey, ct);

    public async Task<bool> AnyAsync(CancellationToken ct = default)
        => await context.EmailTemplates.AnyAsync(ct);

    public async Task AddAsync(EmailTemplate template, CancellationToken ct = default)
        => await context.EmailTemplates.AddAsync(template, ct);

    public async Task SaveChangesAsync(CancellationToken ct = default)
        => await context.SaveChangesAsync(ct);
}