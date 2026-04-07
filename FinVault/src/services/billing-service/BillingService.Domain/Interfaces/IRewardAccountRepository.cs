using BillingService.Domain.Entities;

namespace BillingService.Domain.Interfaces;

public interface IRewardAccountRepository
{
    Task<RewardAccount?> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task AddAsync(RewardAccount account, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}