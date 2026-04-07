namespace BillingService.Domain.Entities;

public class RewardAccount
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid UserId { get; private set; }
    public Guid TierId { get; private set; }
    public int AvailablePoints { get; private set; } = 0;
    public int TotalEarned { get; private set; } = 0;
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAt { get; private set; }

    private RewardAccount() { }

    public static RewardAccount Create(Guid userId, Guid tierId)
    {
        return new RewardAccount
        {
            UserId = userId,
            TierId = tierId
        };
    }

    public void AddPoints(int points, Guid tierId)
    {
        AvailablePoints += points;
        TotalEarned += points;
        TierId = tierId;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void RedeemPoints(int points)
    {
        if (points > AvailablePoints)
            throw new InvalidOperationException("Insufficient points.");
        AvailablePoints -= points;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}