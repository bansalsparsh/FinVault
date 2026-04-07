using FinVault.Shared.Contracts.Billing.Events;
using MassTransit;
using MediatR;
using NotificationService.Application.Commands.RecordAuditEvent;
using NotificationService.Application.Commands.SendEmail;

namespace NotificationService.Infrastructure.Messaging.Consumers;

public class RewardEarnedConsumer(IMediator mediator) : IConsumer<RewardEarnedEvent>
{
    public async Task Consume(ConsumeContext<RewardEarnedEvent> context)
    {
        var msg = context.Message;

        await mediator.Send(new SendEmailCommand(
            UserId: msg.UserId,
            RecipientEmail: string.Empty,
            TemplateKey: "RewardEarned",
            Placeholders: new Dictionary<string, string>
            {
                ["pointsEarned"] = msg.PointsEarned.ToString(),
                ["totalPoints"] = msg.TotalPoints.ToString()
            },
            CorrelationId: msg.CorrelationId
        ));

        await mediator.Send(new RecordAuditEventCommand(
            EventName: "RewardEarned",
            SourceService: "billing-service",
            UserId: msg.UserId,
            EntityType: "Reward",
            EntityId: msg.PaymentId,
            Action: "Earned",
            IsSuccess: true,
            CorrelationId: msg.CorrelationId
        ));
    }
}