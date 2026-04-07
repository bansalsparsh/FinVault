namespace PaymentService.Domain.Entities;

public class Transaction
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid PaymentId { get; private set; }
    public Guid UserId { get; private set; }
    public decimal Amount { get; private set; }
    public string Type { get; private set; } = default!;
    public string? Description { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; } = DateTimeOffset.UtcNow;

    private Transaction() { }

    public static Transaction CreatePayment(Guid paymentId, Guid userId,
        decimal amount, string description)
    {
        return new Transaction
        {
            PaymentId = paymentId,
            UserId = userId,
            Amount = amount,
            Type = "Payment",
            Description = description
        };
    }

    public static Transaction CreateReversal(Guid paymentId, Guid userId,
        decimal amount, string description)
    {
        return new Transaction
        {
            PaymentId = paymentId,
            UserId = userId,
            Amount = amount,
            Type = "Reversal",
            Description = description
        };
    }
}