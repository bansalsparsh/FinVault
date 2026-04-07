using PaymentService.Domain.Entities;
using System.Runtime.ConstrainedExecution;

namespace PaymentService.Domain.Interfaces;

public interface IPaymentSagaRepository
{
    Task<PaymentSaga?> GetByPaymentIdAsync(Guid paymentId, CancellationToken ct = default);
    Task AddAsync(PaymentSaga saga, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}