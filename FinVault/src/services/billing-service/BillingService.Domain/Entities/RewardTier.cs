namespace BillingService.Domain.Entities;

public class RewardTier
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string Name { get; private set; } = default!;
    public int MinPoints { get; private set; }
    public decimal CashbackPercent { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;

    private RewardTier() { }
}