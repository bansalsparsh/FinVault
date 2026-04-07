namespace PaymentService.Domain.Entities;

public class RiskScore
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid UserId { get; private set; }
    public Guid? PaymentId { get; private set; }
    public decimal Score { get; private set; }
    public string Decision { get; private set; } = default!;
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;

    private RiskScore() { }

    public static RiskScore Evaluate(Guid userId, Guid paymentId, decimal amount)
    {
        var score = CalculateScore(amount);
        var decision = score switch
        {
            < 50 => "AutoApproved",
            < 75 => "OTPRequired",
            _ => "Blocked"
        };

        return new RiskScore
        {
            UserId = userId,
            PaymentId = paymentId,
            Score = score,
            Decision = decision
        };
    }

    private static decimal CalculateScore(decimal amount)
    {
        if (amount >= 50000) return 80;
        if (amount >= 20000) return 60;
        if (amount >= 10000) return 40;
        return 20;
    }

    public bool IsBlocked => Decision == "Blocked";
    public bool RequiresOTP => Decision == "OTPRequired";
    public bool IsAutoApproved => Decision == "AutoApproved";
}