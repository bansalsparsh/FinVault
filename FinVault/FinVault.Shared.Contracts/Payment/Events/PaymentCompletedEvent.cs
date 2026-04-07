namespace FinVault.Shared.Contracts.Payment.Events;

public record PaymentCompletedEvent(
    Guid PaymentId,
    Guid UserId,
    Guid CardId,
    Guid BillId,
    decimal Amount,
    Guid CorrelationId
);