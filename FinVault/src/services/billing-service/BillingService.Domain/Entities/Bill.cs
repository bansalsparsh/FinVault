namespace BillingService.Domain.Entities;

public class Bill
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid UserId { get; private set; }
    public Guid CardId { get; private set; }
    public decimal TotalAmount { get; private set; }
    public decimal MinimumDue { get; private set; }
    public decimal AmountPaid { get; private set; } = 0;
    public DateTimeOffset DueDate { get; private set; }
    public string BillingMonth { get; private set; } = default!;
    public string Status { get; private set; } = "Pending";
    public bool IsDeleted { get; private set; } = false;
    public DateTimeOffset? DeletedAt { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAt { get; private set; }

    private Bill() { }

    public static Bill Create(Guid userId, Guid cardId, decimal totalAmount,
        DateTimeOffset dueDate, string billingMonth)
    {
        var minimumDue = Math.Max(totalAmount * 0.05m, 200m);
        return new Bill
        {
            UserId = userId,
            CardId = cardId,
            TotalAmount = totalAmount,
            MinimumDue = minimumDue,
            DueDate = dueDate,
            BillingMonth = billingMonth
        };
    }

    public void ApplyPayment(decimal amount)
    {
        AmountPaid += amount;
        if (AmountPaid >= TotalAmount)
            Status = "Paid";
        else if (AmountPaid > 0)
            Status = "PartiallyPaid";
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void MarkOverdue()
    {
        if (Status == "Pending")
        {
            Status = "Overdue";
            UpdatedAt = DateTimeOffset.UtcNow;
        }
    }

    public void SoftDelete()
    {
        IsDeleted = true;
        DeletedAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}