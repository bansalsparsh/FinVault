using BillingService.Domain.Entities;
using BillingService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BillingService.Infrastructure.Persistence.Repositories;

public class RewardTierRepository(BillingServiceDbContext context) : IRewardTierRepository
{
    public async Task<List<RewardTier>> GetAllAsync(CancellationToken ct = default)
        => await context.RewardTiers.ToListAsync(ct);

    public async Task<RewardTier?> GetByNameAsync(string name, CancellationToken ct = default)
        => await context.RewardTiers.FirstOrDefaultAsync(r => r.Name == name, ct);

    public async Task SaveChangesAsync(CancellationToken ct = default)
        => await context.SaveChangesAsync(ct);
}