using NotificationService.Domain.Entities;

namespace NotificationService.Domain.Interfaces;

public interface IEmailTemplateRepository
{
    Task<EmailTemplate?> GetByKeyAsync(string templateKey, CancellationToken ct = default);
    Task<bool> AnyAsync(CancellationToken ct = default);
    Task AddAsync(EmailTemplate template, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}