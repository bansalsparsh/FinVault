using BillingService.Domain.Entities;
using BillingService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BillingService.Infrastructure.Persistence.Repositories;

public class BillRepository(BillingServiceDbContext context) : IBillRepository
{
    public async Task<Bill?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await context.Bills.FirstOrDefaultAsync(b => b.Id == id && !b.IsDeleted, ct);

    public async Task<List<Bill>> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
        => await context.Bills.Where(b => b.UserId == userId && !b.IsDeleted).ToListAsync(ct);

    public async Task<bool> CardBelongsToAnotherUserAsync(Guid cardId, Guid userId, CancellationToken ct = default)
    => await context.Bills.AnyAsync(b => b.CardId == cardId && b.UserId != userId, ct);

    public async Task<Bill?> GetByCardAndMonthAsync(Guid cardId, string billingMonth, CancellationToken ct = default)
        => await context.Bills.FirstOrDefaultAsync(b => b.CardId == cardId && b.BillingMonth == billingMonth, ct);

    public async Task<List<Bill>> GetUpcomingBillsAsync(Guid userId, CancellationToken ct = default)
        => await context.Bills.Where(b => b.UserId == userId && !b.IsDeleted && (b.Status == "Pending" || b.Status == "Overdue")).OrderBy(b => b.DueDate).ToListAsync(ct);

    public async Task AddAsync(Bill bill, CancellationToken ct = default)
        => await context.Bills.AddAsync(bill, ct);

    public async Task SaveChangesAsync(CancellationToken ct = default)
        => await context.SaveChangesAsync(ct);
}