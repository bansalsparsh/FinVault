namespace FinVault.Shared.Contracts.Billing.Events;

public record RewardEarnedEvent(
    Guid UserId,
    Guid PaymentId,
    int PointsEarned,
    int TotalPoints,
    Guid CorrelationId
);