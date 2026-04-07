namespace BillingService.Domain.Interfaces;

public interface IRewardEarnedPublisher
{
    Task PublishAsync(Guid userId, Guid paymentId,
        int pointsEarned, int totalPoints,
        CancellationToken ct = default);
}