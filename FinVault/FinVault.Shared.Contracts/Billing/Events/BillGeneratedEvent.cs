namespace FinVault.Shared.Contracts.Billing.Events;

public record BillGeneratedEvent(
    Guid BillId,
    Guid UserId,
    Guid CardId,
    decimal TotalAmount,
    DateTimeOffset DueDate,
    string BillingMonth,
    Guid CorrelationId
);