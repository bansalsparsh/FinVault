using FinVault.Shared.Contracts.Payment.Events;
using MassTransit;
using MediatR;
using NotificationService.Application.Commands.RecordAuditEvent;
using NotificationService.Application.Commands.SendEmail;

namespace NotificationService.Infrastructure.Messaging.Consumers;

public class PaymentCompletedConsumer(IMediator mediator) : IConsumer<PaymentCompletedEvent>
{
    public async Task Consume(ConsumeContext<PaymentCompletedEvent> context)
    {
        var msg = context.Message;

        await mediator.Send(new SendEmailCommand(
            UserId: msg.UserId,
            RecipientEmail: string.Empty,
            TemplateKey: "PaymentConfirmation",
            Placeholders: new Dictionary<string, string>
            {
                ["amount"] = msg.Amount.ToString("C"),
                ["paymentId"] = msg.PaymentId.ToString()
            },
            CorrelationId: msg.CorrelationId
        ));

        await mediator.Send(new RecordAuditEventCommand(
            EventName: "PaymentCompleted",
            SourceService: "payment-service",
            UserId: msg.UserId,
            EntityType: "Payment",
            EntityId: msg.PaymentId,
            Action: "Completed",
            IsSuccess: true,
            CorrelationId: msg.CorrelationId
        ));
    }
}