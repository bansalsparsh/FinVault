namespace PaymentService.Domain.Events;

public record PaymentCompletedDomainEvent(
    Guid PaymentId,
    Guid UserId,
    Guid CardId,
    Guid BillId,
    decimal Amount
);