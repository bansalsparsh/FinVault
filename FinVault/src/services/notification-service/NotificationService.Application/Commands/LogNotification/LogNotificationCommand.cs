using MediatR;

namespace NotificationService.Application.Commands.LogNotification;

public record LogNotificationCommand(
    Guid UserId,
    string RecipientEmail,
    string TemplateKey,
    string Status,
    string? FailureReason,
    Guid? CorrelationId
) : IRequest<Unit>;