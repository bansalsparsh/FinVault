using BillingService.Domain.Entities;

namespace BillingService.Domain.Interfaces;

public interface IBillRepository
{
    Task<Bill?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<Bill>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task<bool> CardBelongsToAnotherUserAsync(Guid cardId, Guid userId, CancellationToken ct = default);
    Task<Bill?> GetByCardAndMonthAsync(Guid cardId, string billingMonth, CancellationToken ct = default);
    Task<List<Bill>> GetUpcomingBillsAsync(Guid userId, CancellationToken ct = default);
    Task AddAsync(Bill bill, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}