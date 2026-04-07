namespace PaymentService.Application.Sagas;

public record OtpVerifiedEvent(
    Guid CorrelationId,
    Guid UserId
);