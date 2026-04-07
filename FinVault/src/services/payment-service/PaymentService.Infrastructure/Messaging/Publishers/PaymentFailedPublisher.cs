using FinVault.Shared.Contracts.Payment.Events;
using MassTransit;
using PaymentService.Domain.Interfaces;

namespace PaymentService.Infrastructure.Messaging.Publishers;

public class PaymentFailedPublisher(IPublishEndpoint publishEndpoint) : IPaymentFailedPublisher
{
    public async Task PublishAsync(Guid paymentId, Guid userId,
        string reason, CancellationToken ct = default)
    {
        await publishEndpoint.Publish(new PaymentFailedEvent(
            PaymentId: paymentId,
            UserId: userId,
            Reason: reason,
            CorrelationId: Guid.NewGuid()
        ), ct);
    }
}