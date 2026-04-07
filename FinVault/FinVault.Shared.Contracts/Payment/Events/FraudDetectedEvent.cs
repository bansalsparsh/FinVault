namespace FinVault.Shared.Contracts.Payment.Events;

public record FraudDetectedEvent(
    Guid PaymentId,
    Guid UserId,
    decimal RiskScore,
    string AlertType,
    Guid CorrelationId
);