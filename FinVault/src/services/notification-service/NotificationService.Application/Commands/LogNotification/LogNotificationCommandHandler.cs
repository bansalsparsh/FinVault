using MediatR;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Interfaces;

namespace NotificationService.Application.Commands.LogNotification;

public class LogNotificationCommandHandler(
    INotificationLogRepository notificationLogRepository
) : IRequestHandler<LogNotificationCommand, Unit>
{
    public async Task<Unit> Handle(LogNotificationCommand command, CancellationToken ct)
    {
        var log = command.Status == "Sent"
            ? NotificationLog.CreateSent(command.UserId, command.RecipientEmail,
                command.TemplateKey, command.CorrelationId)
            : NotificationLog.CreateFailed(command.UserId, command.RecipientEmail,
                command.TemplateKey, command.FailureReason ?? "Unknown", command.CorrelationId);

        await notificationLogRepository.AddAsync(log, ct);
        await notificationLogRepository.SaveChangesAsync(ct);

        return Unit.Value;
    }
}