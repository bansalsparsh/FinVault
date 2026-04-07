using BillingService.Domain.Entities;

namespace BillingService.Domain.Interfaces;

public interface IRewardTransactionRepository
{
    Task<List<RewardTransaction>> GetByAccountIdAsync(Guid accountId, CancellationToken ct = default);
    Task AddAsync(RewardTransaction transaction, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}