namespace PaymentService.Domain.Interfaces;

public interface IPaymentFailedPublisher
{
    Task PublishAsync(Guid paymentId, Guid userId,
        string reason, CancellationToken ct = default);
}