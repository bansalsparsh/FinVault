using FinVault.Shared.Contracts.Card.Events;
using MassTransit;
using MediatR;
using NotificationService.Application.Commands.RecordAuditEvent;
using NotificationService.Application.Commands.SendEmail;

namespace NotificationService.Infrastructure.Messaging.Consumers;

public class CardExpirySoonConsumer(IMediator mediator) : IConsumer<CardExpirySoonEvent>
{
    public async Task Consume(ConsumeContext<CardExpirySoonEvent> context)
    {
        var msg = context.Message;

        await mediator.Send(new SendEmailCommand(
            UserId: msg.UserId,
            RecipientEmail: string.Empty,
            TemplateKey: "CardExpirySoon",
            Placeholders: new Dictionary<string, string>
            {
                ["maskedNumber"] = msg.MaskedNumber,
                ["expiryMonth"] = msg.ExpiryMonth.ToString(),
                ["expiryYear"] = msg.ExpiryYear.ToString()
            },
            CorrelationId: msg.CorrelationId
        ));

        await mediator.Send(new RecordAuditEventCommand(
            EventName: "CardExpirySoon",
            SourceService: "card-service",
            UserId: msg.UserId,
            EntityType: "Card",
            EntityId: msg.CardId,
            Action: "ExpirySoon",
            IsSuccess: true,
            CorrelationId: msg.CorrelationId
        ));
    }
}