using FinVault.Shared.Contracts.Billing.Events;
using MassTransit;
using MediatR;
using NotificationService.Application.Commands.RecordAuditEvent;
using NotificationService.Application.Commands.SendEmail;

namespace NotificationService.Infrastructure.Messaging.Consumers;

public class BillDueReminderConsumer(IMediator mediator) : IConsumer<BillDueReminderEvent>
{
    public async Task Consume(ConsumeContext<BillDueReminderEvent> context)
    {
        var msg = context.Message;

        await mediator.Send(new SendEmailCommand(
            UserId: msg.UserId,
            RecipientEmail: string.Empty,
            TemplateKey: "BillDueReminder",
            Placeholders: new Dictionary<string, string>
            {
                ["amountDue"] = msg.AmountDue.ToString("C"),
                ["dueDate"] = msg.DueDate.ToString("dd MMM yyyy")
            },
            CorrelationId: msg.CorrelationId
        ));

        await mediator.Send(new RecordAuditEventCommand(
            EventName: "BillDueReminder",
            SourceService: "billing-service",
            UserId: msg.UserId,
            EntityType: "Bill",
            EntityId: msg.BillId,
            Action: "ReminderSent",
            IsSuccess: true,
            CorrelationId: msg.CorrelationId
        ));
    }
}