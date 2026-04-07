using BillingService.Domain.Interfaces;
using FinVault.Shared.Contracts.Billing.Events;
using MassTransit;

namespace BillingService.Infrastructure.Messaging.Publishers;

public class RewardEarnedPublisher(IPublishEndpoint publishEndpoint) : IRewardEarnedPublisher
{
    public async Task PublishAsync(Guid userId, Guid paymentId,
        int pointsEarned, int totalPoints,
        CancellationToken ct = default)
    {
        await publishEndpoint.Publish(new RewardEarnedEvent(
            UserId: userId,
            PaymentId: paymentId,
            PointsEarned: pointsEarned,
            TotalPoints: totalPoints,
            CorrelationId: Guid.NewGuid()
        ), ct);
    }
}