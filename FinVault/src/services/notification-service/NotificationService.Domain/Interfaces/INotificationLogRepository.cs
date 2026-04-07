using NotificationService.Domain.Entities;

namespace NotificationService.Domain.Interfaces;

public interface INotificationLogRepository
{
    Task<List<NotificationLog>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task AddAsync(NotificationLog log, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}