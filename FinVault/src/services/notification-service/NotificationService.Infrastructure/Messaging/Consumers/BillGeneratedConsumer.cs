using FinVault.Shared.Contracts.Billing.Events;
using MassTransit;
using MediatR;
using NotificationService.Application.Commands.RecordAuditEvent;
using NotificationService.Application.Commands.SendEmail;

namespace NotificationService.Infrastructure.Messaging.Consumers;

public class BillGeneratedConsumer(IMediator mediator) : IConsumer<BillGeneratedEvent>
{
    public async Task Consume(ConsumeContext<BillGeneratedEvent> context)
    {
        var msg = context.Message;

        await mediator.Send(new SendEmailCommand(
            UserId: msg.UserId,
            RecipientEmail: string.Empty,
            TemplateKey: "BillGenerated",
            Placeholders: new Dictionary<string, string>
            {
                ["billingMonth"] = msg.BillingMonth,
                ["totalAmount"] = msg.TotalAmount.ToString("C"),
                ["dueDate"] = msg.DueDate.ToString("dd MMM yyyy")
            },
            CorrelationId: msg.CorrelationId
        ));

        await mediator.Send(new RecordAuditEventCommand(
            EventName: "BillGenerated",
            SourceService: "billing-service",
            UserId: msg.UserId,
            EntityType: "Bill",
            EntityId: msg.BillId,
            Action: "Created",
            IsSuccess: true,
            CorrelationId: msg.CorrelationId
        ));
    }
}