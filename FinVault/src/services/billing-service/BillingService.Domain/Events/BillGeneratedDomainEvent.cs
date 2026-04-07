namespace BillingService.Domain.Events;

public record BillGeneratedDomainEvent(
    Guid BillId,
    Guid UserId,
    Guid CardId,
    decimal TotalAmount,
    DateTimeOffset DueDate,
    string BillingMonth
);