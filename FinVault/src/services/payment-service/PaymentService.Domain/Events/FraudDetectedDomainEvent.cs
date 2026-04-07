namespace PaymentService.Domain.Events;

public record FraudDetectedDomainEvent(
    Guid PaymentId,
    Guid UserId,
    decimal RiskScore,
    string AlertType
);