using Microsoft.EntityFrameworkCore;
using PaymentService.Domain.Entities;
using PaymentService.Domain.Interfaces;

namespace PaymentService.Infrastructure.Persistence.Repositories;

public class RiskScoreRepository(PaymentServiceDbContext context) : IRiskScoreRepository
{
    public async Task<RiskScore?> GetByPaymentIdAsync(Guid paymentId, CancellationToken ct = default)
        => await context.RiskScores
            .FirstOrDefaultAsync(r => r.PaymentId == paymentId, ct);

    public async Task AddAsync(RiskScore riskScore, CancellationToken ct = default)
        => await context.RiskScores.AddAsync(riskScore, ct);

    public async Task SaveChangesAsync(CancellationToken ct = default)
        => await context.SaveChangesAsync(ct);
}