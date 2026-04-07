using Microsoft.EntityFrameworkCore;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Interfaces;

namespace NotificationService.Infrastructure.Persistence.Repositories;

public class AuditLogRepository(NotificationServiceDbContext context) : IAuditLogRepository
{
    public async Task<List<AuditLog>> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
        => await context.AuditLogs
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(ct);

    public async Task<List<AuditLog>> GetByEntityTypeAsync(string entityType, CancellationToken ct = default)
        => await context.AuditLogs
            .Where(a => a.EntityType == entityType)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(ct);

    public async Task AddAsync(AuditLog log, CancellationToken ct = default)
        => await context.AuditLogs.AddAsync(log, ct);

    public async Task SaveChangesAsync(CancellationToken ct = default)
        => await context.SaveChangesAsync(ct);
}