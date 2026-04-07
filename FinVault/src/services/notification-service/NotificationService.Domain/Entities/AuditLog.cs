namespace NotificationService.Domain.Entities;

public class AuditLog
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string EventName { get; private set; } = default!;
    public string SourceService { get; private set; } = default!;
    public Guid? UserId { get; private set; }
    public string? EntityType { get; private set; }
    public Guid? EntityId { get; private set; }
    public string Action { get; private set; } = default!;
    public bool IsSuccess { get; private set; }
    public Guid? CorrelationId { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;

    private AuditLog() { }

    public static AuditLog Create(string eventName, string sourceService,
        Guid? userId, string? entityType, Guid? entityId,
        string action, bool isSuccess, Guid? correlationId)
    {
        return new AuditLog
        {
            EventName = eventName,
            SourceService = sourceService,
            UserId = userId,
            EntityType = entityType,
            EntityId = entityId,
            Action = action,
            IsSuccess = isSuccess,
            CorrelationId = correlationId
        };
    }
}