namespace PaymentService.Domain.Events;

public record PaymentInitiatedDomainEvent(
    Guid PaymentId,
    Guid UserId,
    Guid CardId,
    Guid BillId,
    decimal Amount
);