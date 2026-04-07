using FinVault.Shared.Contracts.Payment.Events;
using MassTransit;
using MediatR;
using NotificationService.Application.Commands.RecordAuditEvent;
using NotificationService.Application.Commands.SendEmail;

namespace NotificationService.Infrastructure.Messaging.Consumers;

public class FraudDetectedConsumer(IMediator mediator) : IConsumer<FraudDetectedEvent>
{
    public async Task Consume(ConsumeContext<FraudDetectedEvent> context)
    {
        var msg = context.Message;

        await mediator.Send(new SendEmailCommand(
            UserId: msg.UserId,
            RecipientEmail: string.Empty,
            TemplateKey: "FraudAlert",
            Placeholders: new Dictionary<string, string>
            {
                ["riskScore"] = msg.RiskScore.ToString(),
                ["alertType"] = msg.AlertType
            },
            CorrelationId: msg.CorrelationId
        ));

        await mediator.Send(new RecordAuditEventCommand(
            EventName: "FraudDetected",
            SourceService: "payment-service",
            UserId: msg.UserId,
            EntityType: "Payment",
            EntityId: msg.PaymentId,
            Action: "FraudDetected",
            IsSuccess: false,
            CorrelationId: msg.CorrelationId
        ));
    }
}