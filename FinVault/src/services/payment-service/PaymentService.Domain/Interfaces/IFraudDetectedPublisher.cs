namespace PaymentService.Domain.Interfaces;

public interface IFraudDetectedPublisher
{
    Task PublishAsync(Guid paymentId, Guid userId,
        decimal riskScore, string alertType, CancellationToken ct = default);
}