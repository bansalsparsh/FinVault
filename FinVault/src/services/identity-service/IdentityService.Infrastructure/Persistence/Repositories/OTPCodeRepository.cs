using IdentityService.Domain.Entities;
using IdentityService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace IdentityService.Infrastructure.Persistence.Repositories;

public class OTPCodeRepository(IdentityDbContext context) : IOTPCodeRepository
{
    public async Task<OTPCode?> GetLatestAsync(Guid userId, string purpose, CancellationToken ct = default)
        => await context.OTPCodes
            .Where(o => o.UserId == userId && o.Purpose == purpose)
            .OrderByDescending(o => o.CreatedAt)
            .FirstOrDefaultAsync(ct);

    public async Task AddAsync(OTPCode code, CancellationToken ct = default)
        => await context.OTPCodes.AddAsync(code, ct);

    public async Task SaveChangesAsync(CancellationToken ct = default)
        => await context.SaveChangesAsync(ct);
}