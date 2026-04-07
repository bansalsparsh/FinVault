namespace BillingService.Domain.Interfaces;

public interface IBillDueReminderPublisher
{
    Task PublishAsync(Guid billId, Guid userId,
        decimal amountDue, DateTimeOffset dueDate,
        CancellationToken ct = default);
}