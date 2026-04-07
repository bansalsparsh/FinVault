using MediatR;
using NotificationService.Domain.Entities;
using NotificationService.Domain.Interfaces;

namespace NotificationService.Application.Commands.SendEmail;

public class SendEmailCommandHandler(
    IEmailTemplateRepository templateRepository,
    INotificationLogRepository notificationLogRepository,
    IEmailSender emailSender
) : IRequestHandler<SendEmailCommand, Unit>
{
    public async Task<Unit> Handle(SendEmailCommand command, CancellationToken ct)
    {
        var template = await templateRepository.GetByKeyAsync(command.TemplateKey, ct);
        if (template is null)
            throw new KeyNotFoundException($"Email template '{command.TemplateKey}' not found.");

        var renderedBody = template.Render(command.Placeholders);

        try
        {
            await emailSender.SendAsync(command.RecipientEmail, template.Subject, renderedBody, ct);

            var log = NotificationLog.CreateSent(
                command.UserId, command.RecipientEmail,
                command.TemplateKey, command.CorrelationId);

            await notificationLogRepository.AddAsync(log, ct);
            await notificationLogRepository.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            var log = NotificationLog.CreateFailed(
                command.UserId, command.RecipientEmail,
                command.TemplateKey, ex.Message, command.CorrelationId);

            await notificationLogRepository.AddAsync(log, ct);
            await notificationLogRepository.SaveChangesAsync(ct);
        }

        return Unit.Value;
    }
}