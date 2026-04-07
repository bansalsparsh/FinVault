using BillingService.Domain.Interfaces;
using FinVault.Shared.Contracts.Billing.Events;
using MassTransit;

namespace BillingService.Infrastructure.Messaging.Publishers;

public class BillDueReminderPublisher(IPublishEndpoint publishEndpoint) : IBillDueReminderPublisher
{
    public async Task PublishAsync(Guid billId, Guid userId,
        decimal amountDue, DateTimeOffset dueDate,
        CancellationToken ct = default)
    {
        await publishEndpoint.Publish(new BillDueReminderEvent(
            BillId: billId,
            UserId: userId,
            AmountDue: amountDue,
            DueDate: dueDate,
            CorrelationId: Guid.NewGuid()
        ), ct);
    }
}