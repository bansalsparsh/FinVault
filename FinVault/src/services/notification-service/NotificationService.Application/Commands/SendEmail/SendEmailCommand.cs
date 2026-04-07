using MediatR;

namespace NotificationService.Application.Commands.SendEmail;

public record SendEmailCommand(
    Guid UserId,
    string RecipientEmail,
    string TemplateKey,
    Dictionary<string, string> Placeholders,
    Guid? CorrelationId
) : IRequest<Unit>;