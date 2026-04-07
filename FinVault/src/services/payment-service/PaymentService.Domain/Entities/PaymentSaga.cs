namespace PaymentService.Domain.Entities;

public class PaymentSaga
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid PaymentId { get; private set; }
    public string CurrentState { get; private set; } = "Initiated";
    public decimal RiskScore { get; private set; }
    public int? RewardPointsGranted { get; private set; }
    public string? CompensationReason { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAt { get; private set; }

    private PaymentSaga() { }

    public static PaymentSaga Create(Guid paymentId)
    {
        return new PaymentSaga
        {
            Id = Guid.NewGuid(),
            PaymentId = paymentId
        };
    }

    public void UpdateState(string state)
    {
        CurrentState = state;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void SetRiskScore(decimal score)
    {
        RiskScore = score;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void SetCompensationReason(string reason)
    {
        CompensationReason = reason;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}