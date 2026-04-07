namespace FinVault.Shared.Contracts.Payment.Events;

public record PaymentInitiatedEvent(
    Guid PaymentId,
    Guid UserId,
    Guid CardId,
    Guid BillId,
    decimal Amount,
    Guid CorrelationId
);