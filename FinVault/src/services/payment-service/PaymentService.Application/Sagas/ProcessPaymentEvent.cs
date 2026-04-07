namespace PaymentService.Application.Sagas;

public record ProcessPaymentEvent(
    Guid CorrelationId,
    Guid UserId
);