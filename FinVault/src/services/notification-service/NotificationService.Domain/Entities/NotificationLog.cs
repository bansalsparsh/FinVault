namespace NotificationService.Domain.Entities;

public class NotificationLog
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid UserId { get; private set; }
    public string RecipientEmail { get; private set; } = default!;
    public string TemplateKey { get; private set; } = default!;
    public string Status { get; private set; } = default!;
    public string? FailureReason { get; private set; }
    public Guid? CorrelationId { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;

    private NotificationLog() { }

    public static NotificationLog CreateSent(Guid userId, string recipientEmail,
        string templateKey, Guid? correlationId)
    {
        return new NotificationLog
        {
            UserId = userId,
            RecipientEmail = recipientEmail,
            TemplateKey = templateKey,
            Status = "Sent",
            CorrelationId = correlationId
        };
    }

    public static NotificationLog CreateFailed(Guid userId, string recipientEmail,
        string templateKey, string failureReason, Guid? correlationId)
    {
        return new NotificationLog
        {
            UserId = userId,
            RecipientEmail = recipientEmail,
            TemplateKey = templateKey,
            Status = "Failed",
            FailureReason = failureReason,
            CorrelationId = correlationId
        };
    }
}