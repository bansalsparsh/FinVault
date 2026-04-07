namespace BillingService.Domain.Events;

public record BillDueReminderDomainEvent(
    Guid BillId,
    Guid UserId,
    decimal AmountDue,
    DateTimeOffset DueDate
);