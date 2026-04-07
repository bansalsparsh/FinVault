namespace BillingService.Domain.Interfaces;

public interface IBillGeneratedPublisher
{
    Task PublishAsync(Guid billId, Guid userId, Guid cardId,
        decimal totalAmount, DateTimeOffset dueDate, string billingMonth,
        CancellationToken ct = default);
}