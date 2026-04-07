using BillingService.Domain.Entities;
using BillingService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BillingService.Infrastructure.Persistence.Repositories;

public class RewardAccountRepository(BillingServiceDbContext context) : IRewardAccountRepository
{
    public async Task<RewardAccount?> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
        => await context.RewardAccounts.FirstOrDefaultAsync(r => r.UserId == userId, ct);

    public async Task AddAsync(RewardAccount account, CancellationToken ct = default)
        => await context.RewardAccounts.AddAsync(account, ct);

    public async Task SaveChangesAsync(CancellationToken ct = default)
        => await context.SaveChangesAsync(ct);
}