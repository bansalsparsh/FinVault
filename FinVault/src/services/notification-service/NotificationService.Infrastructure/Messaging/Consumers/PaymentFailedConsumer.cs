using FinVault.Shared.Contracts.Payment.Events;
using MassTransit;
using MediatR;
using NotificationService.Application.Commands.RecordAuditEvent;
using NotificationService.Application.Commands.SendEmail;

namespace NotificationService.Infrastructure.Messaging.Consumers;

public class PaymentFailedConsumer(IMediator mediator) : IConsumer<PaymentFailedEvent>
{
    public async Task Consume(ConsumeContext<PaymentFailedEvent> context)
    {
        var msg = context.Message;

        await mediator.Send(new SendEmailCommand(
            UserId: msg.UserId,
            RecipientEmail: string.Empty,
            TemplateKey: "PaymentFailed",
            Placeholders: new Dictionary<string, string>
            {
                ["reason"] = msg.Reason,
                ["paymentId"] = msg.PaymentId.ToString()
            },
            CorrelationId: msg.CorrelationId
        ));

        await mediator.Send(new RecordAuditEventCommand(
            EventName: "PaymentFailed",
            SourceService: "payment-service",
            UserId: msg.UserId,
            EntityType: "Payment",
            EntityId: msg.PaymentId,
            Action: "Failed",
            IsSuccess: false,
            CorrelationId: msg.CorrelationId
        ));
    }
}