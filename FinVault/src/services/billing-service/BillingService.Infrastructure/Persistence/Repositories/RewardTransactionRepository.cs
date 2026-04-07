using BillingService.Domain.Entities;
using BillingService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BillingService.Infrastructure.Persistence.Repositories;

public class RewardTransactionRepository(BillingServiceDbContext context) : IRewardTransactionRepository
{
    public async Task<List<RewardTransaction>> GetByAccountIdAsync(Guid accountId, CancellationToken ct = default)
        => await context.RewardTransactions
            .Where(r => r.RewardAccountId == accountId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(ct);

    public async Task AddAsync(RewardTransaction transaction, CancellationToken ct = default)
        => await context.RewardTransactions.AddAsync(transaction, ct);

    public async Task SaveChangesAsync(CancellationToken ct = default)
        => await context.SaveChangesAsync(ct);
}