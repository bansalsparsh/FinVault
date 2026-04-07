using FinVault.Shared.Contracts.Identity.Events;
using MassTransit;
using MediatR;
using NotificationService.Application.Commands.RecordAuditEvent;
using NotificationService.Application.Commands.SendEmail;

namespace NotificationService.Infrastructure.Messaging.Consumers;

public class UserRegisteredConsumer(IMediator mediator) : IConsumer<UserRegisteredEvent>
{
    public async Task Consume(ConsumeContext<UserRegisteredEvent> context)
    {
        var msg = context.Message;

        await mediator.Send(new SendEmailCommand(
            UserId: msg.UserId,
            RecipientEmail: msg.Email,
            TemplateKey: "WelcomeEmail",
            Placeholders: new Dictionary<string, string>
            {
                ["firstName"] = msg.FirstName
            },
            CorrelationId: msg.CorrelationId
        ));

        await mediator.Send(new RecordAuditEventCommand(
            EventName: "UserRegistered",
            SourceService: "identity-service",
            UserId: msg.UserId,
            EntityType: "User",
            EntityId: msg.UserId,
            Action: "Created",
            IsSuccess: true,
            CorrelationId: msg.CorrelationId
        ));
    }
}