namespace FinVault.Shared.Contracts.Payment.Events;

public record PaymentFailedEvent(
    Guid PaymentId,
    Guid UserId,
    string Reason,
    Guid CorrelationId
);