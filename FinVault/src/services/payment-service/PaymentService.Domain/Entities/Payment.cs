namespace PaymentService.Domain.Entities;

public class Payment
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid UserId { get; private set; }
    public Guid CardId { get; private set; }
    public Guid BillId { get; private set; }
    public decimal Amount { get; private set; }
    public string PaymentType { get; private set; } = default!;
    public string Status { get; private set; } = "Initiated";
    public string? FailureReason { get; private set; }
    public bool IsDeleted { get; private set; } = false;
    public DateTimeOffset? DeletedAt { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAt { get; private set; }

    private Payment() { }

    public static Payment Create(Guid userId, Guid cardId, Guid billId,
        decimal amount, string paymentType)
    {
        return new Payment
        {
            UserId = userId,
            CardId = cardId,
            BillId = billId,
            Amount = amount,
            PaymentType = paymentType
        };
    }

    public void Complete()
    {
        Status = "Completed";
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Fail(string reason)
    {
        Status = "Failed";
        FailureReason = reason;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Reverse()
    {
        Status = "Reversed";
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void SoftDelete()
    {
        IsDeleted = true;
        DeletedAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}