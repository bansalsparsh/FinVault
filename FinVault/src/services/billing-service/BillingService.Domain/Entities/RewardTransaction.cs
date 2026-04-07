namespace BillingService.Domain.Entities;

public class RewardTransaction
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid RewardAccountId { get; private set; }
    public Guid? PaymentId { get; private set; }
    public string Type { get; private set; } = default!;
    public int Points { get; private set; }
    public string? Description { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;

    private RewardTransaction() { }

    public static RewardTransaction CreateEarned(Guid rewardAccountId,
        Guid paymentId, int points, decimal paymentAmount)
    {
        return new RewardTransaction
        {
            RewardAccountId = rewardAccountId,
            PaymentId = paymentId,
            Type = "Earned",
            Points = points,
            Description = $"Earned {points} pts on Rs.{paymentAmount:N0} payment"
        };
    }

    public static RewardTransaction CreateRedeemed(Guid rewardAccountId, int points)
    {
        return new RewardTransaction
        {
            RewardAccountId = rewardAccountId,
            Type = "Redeemed",
            Points = -points,
            Description = $"Redeemed {points} pts"
        };
    }
}