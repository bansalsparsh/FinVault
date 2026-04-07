namespace PaymentService.Domain.Events;

public record PaymentFailedDomainEvent(
    Guid PaymentId,
    Guid UserId,
    string Reason
);