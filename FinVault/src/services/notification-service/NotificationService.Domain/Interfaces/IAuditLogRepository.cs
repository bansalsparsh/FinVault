using NotificationService.Domain.Entities;

namespace NotificationService.Domain.Interfaces;

public interface IAuditLogRepository
{
    Task<List<AuditLog>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task<List<AuditLog>> GetByEntityTypeAsync(string entityType, CancellationToken ct = default);
    Task AddAsync(AuditLog log, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}