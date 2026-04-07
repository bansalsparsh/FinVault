using Microsoft.EntityFrameworkCore;
using PaymentService.Domain.Entities;
using PaymentService.Domain.Interfaces;

namespace PaymentService.Infrastructure.Persistence.Repositories;

public class TransactionRepository(PaymentServiceDbContext context) : ITransactionRepository
{
    public async Task<List<Transaction>> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
        => await context.Transactions
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(ct);

    public async Task<List<Transaction>> GetByPaymentIdAsync(Guid paymentId, CancellationToken ct = default)
        => await context.Transactions
            .Where(t => t.PaymentId == paymentId)
            .ToListAsync(ct);

    public async Task AddAsync(Transaction transaction, CancellationToken ct = default)
        => await context.Transactions.AddAsync(transaction, ct);

    public async Task SaveChangesAsync(CancellationToken ct = default)
        => await context.SaveChangesAsync(ct);
}