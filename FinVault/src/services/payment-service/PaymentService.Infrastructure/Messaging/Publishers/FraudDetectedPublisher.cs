using FinVault.Shared.Contracts.Payment.Events;
using MassTransit;
using PaymentService.Domain.Interfaces;

namespace PaymentService.Infrastructure.Messaging.Publishers;

public class FraudDetectedPublisher(IPublishEndpoint publishEndpoint) : IFraudDetectedPublisher
{
    public async Task PublishAsync(Guid paymentId, Guid userId,
        decimal riskScore, string alertType, CancellationToken ct = default)
    {
        await publishEndpoint.Publish(new FraudDetectedEvent(
            PaymentId: paymentId,
            UserId: userId,
            RiskScore: riskScore,
            AlertType: alertType,
            CorrelationId: Guid.NewGuid()
        ), ct);
    }
}