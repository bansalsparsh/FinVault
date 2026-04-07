namespace PaymentService.Domain.Interfaces;

public interface IPaymentCompletedPublisher
{
    Task PublishAsync(Guid paymentId, Guid userId, Guid cardId,
        Guid billId, decimal amount, CancellationToken ct = default);
}