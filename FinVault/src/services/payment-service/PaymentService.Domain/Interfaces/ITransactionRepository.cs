using PaymentService.Domain.Entities;

namespace PaymentService.Domain.Interfaces;

public interface ITransactionRepository
{
    Task<List<Transaction>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task<List<Transaction>> GetByPaymentIdAsync(Guid paymentId, CancellationToken ct = default);
    Task AddAsync(Transaction transaction, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}