namespace BillingService.Domain.Events;

public record RewardEarnedDomainEvent(
    Guid UserId,
    Guid PaymentId,
    int PointsEarned,
    int TotalPoints
);