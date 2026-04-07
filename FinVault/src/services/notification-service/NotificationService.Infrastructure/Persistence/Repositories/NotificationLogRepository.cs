using Microsoft.EntityFrameworkCore;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Interfaces;

namespace NotificationService.Infrastructure.Persistence.Repositories;

public class NotificationLogRepository(NotificationServiceDbContext context) : INotificationLogRepository
{
    public async Task<List<NotificationLog>> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
        => await context.NotificationLogs
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync(ct);

    public async Task AddAsync(NotificationLog log, CancellationToken ct = default)
        => await context.NotificationLogs.AddAsync(log, ct);

    public async Task SaveChangesAsync(CancellationToken ct = default)
        => await context.SaveChangesAsync(ct);
}