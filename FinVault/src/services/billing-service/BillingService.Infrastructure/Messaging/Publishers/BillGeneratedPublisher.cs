using BillingService.Domain.Interfaces;
using FinVault.Shared.Contracts.Billing.Events;
using MassTransit;

namespace BillingService.Infrastructure.Messaging.Publishers;

public class BillGeneratedPublisher(IPublishEndpoint publishEndpoint) : IBillGeneratedPublisher
{
    public async Task PublishAsync(Guid billId, Guid userId, Guid cardId,
        decimal totalAmount, DateTimeOffset dueDate, string billingMonth,
        CancellationToken ct = default)
    {
        await publishEndpoint.Publish(new BillGeneratedEvent(
            BillId: billId,
            UserId: userId,
            CardId: cardId,
            TotalAmount: totalAmount,
            DueDate: dueDate,
            BillingMonth: billingMonth,
            CorrelationId: Guid.NewGuid()
        ), ct);
    }
}