namespace CardService.Domain.Entities;

public class CreditCard
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid UserId { get; private set; }
    public string MaskedNumber { get; private set; } = default!;
    public string CardholderName { get; private set; } = default!;
    public int ExpiryMonth { get; private set; }
    public int ExpiryYear { get; private set; }
    public Guid IssuerId { get; private set; }
    public decimal CreditLimit { get; private set; }
    public decimal OutstandingBalance { get; private set; } = 0;
    public int BillingCycleStartDay { get; private set; }
    public bool IsDefault { get; private set; } = false;
    public bool IsVerified { get; private set; } = false;
    public bool IsDeleted { get; private set; } = false;
    public DateTimeOffset? DeletedAt { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAt { get; private set; }

    private CreditCard() { }

    public static CreditCard Create(Guid userId, string maskedNumber, string cardholderName,
        int expiryMonth, int expiryYear, Guid issuerId,
        decimal creditLimit, int billingCycleStartDay)
    {
        return new CreditCard
        {
            UserId = userId,
            MaskedNumber = maskedNumber,
            CardholderName = cardholderName,
            ExpiryMonth = expiryMonth,
            ExpiryYear = expiryYear,
            IssuerId = issuerId,
            CreditLimit = creditLimit,
            BillingCycleStartDay = billingCycleStartDay
        };
    }

    public void SetAsDefault()
    {
        IsDefault = true;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void RemoveDefault()
    {
        IsDefault = false;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Verify()
    {
        IsVerified = true;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void UpdateLimit(decimal newLimit)
    {
        CreditLimit = newLimit;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void DeductOutstandingBalance(decimal amount)
    {
        OutstandingBalance -= amount;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void SoftDelete()
    {
        IsDeleted = true;
        DeletedAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}