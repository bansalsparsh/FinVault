using IdentityService.Domain.Entities;

namespace IdentityService.Domain.Interfaces;

public interface IOTPCodeRepository
{
    Task<OTPCode?> GetLatestAsync(Guid userId, string purpose, CancellationToken ct = default);
    Task AddAsync(OTPCode code, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}