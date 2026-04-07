namespace BillingService.Domain.Entities;

public class PaymentSchedule
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid BillId { get; private set; }
    public Guid UserId { get; private set; }
    public decimal Amount { get; private set; }
    public DateTimeOffset ScheduledDate { get; private set; }
    public string Status { get; private set; } = "Pending";
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAt { get; private set; }

    private PaymentSchedule() { }

    public static PaymentSchedule Create(Guid billId, Guid userId,
        decimal amount, DateTimeOffset scheduledDate)
    {
        return new PaymentSchedule
        {
            BillId = billId,
            UserId = userId,
            Amount = amount,
            ScheduledDate = scheduledDate
        };
    }

    public void MarkExecuted()
    {
        Status = "Executed";
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Cancel()
    {
        Status = "Cancelled";
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}