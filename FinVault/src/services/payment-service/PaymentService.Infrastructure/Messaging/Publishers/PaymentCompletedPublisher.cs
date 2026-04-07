using FinVault.Shared.Contracts.Payment.Events;
using MassTransit;
using PaymentService.Domain.Interfaces;

namespace PaymentService.Infrastructure.Messaging.Publishers;

public class PaymentCompletedPublisher(IPublishEndpoint publishEndpoint) : IPaymentCompletedPublisher
{
    public async Task PublishAsync(Guid paymentId, Guid userId, Guid cardId,
        Guid billId, decimal amount, CancellationToken ct = default)
    {
        await publishEndpoint.Publish(new PaymentCompletedEvent(
            PaymentId: paymentId,
            UserId: userId,
            CardId: cardId,
            BillId: billId,
            Amount: amount,
            CorrelationId: Guid.NewGuid()
        ), ct);
    }
}