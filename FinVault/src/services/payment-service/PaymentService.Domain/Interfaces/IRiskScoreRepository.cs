using PaymentService.Domain.Entities;

namespace PaymentService.Domain.Interfaces;

public interface IRiskScoreRepository
{
    Task<RiskScore?> GetByPaymentIdAsync(Guid paymentId, CancellationToken ct = default);
    Task AddAsync(RiskScore riskScore, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}