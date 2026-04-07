namespace FinVault.Shared.Contracts.Billing.Events;

public record BillDueReminderEvent(
    Guid BillId,
    Guid UserId,
    decimal AmountDue,
    DateTimeOffset DueDate,
    Guid CorrelationId
);