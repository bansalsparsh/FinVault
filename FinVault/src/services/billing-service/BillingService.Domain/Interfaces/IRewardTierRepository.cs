using BillingService.Domain.Entities;

namespace BillingService.Domain.Interfaces;

public interface IRewardTierRepository
{
    Task<List<RewardTier>> GetAllAsync(CancellationToken ct = default);
    Task<RewardTier?> GetByNameAsync(string name, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}