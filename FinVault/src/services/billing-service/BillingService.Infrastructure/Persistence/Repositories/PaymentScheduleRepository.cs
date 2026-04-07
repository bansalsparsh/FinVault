using BillingService.Domain.Entities;
using BillingService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BillingService.Infrastructure.Persistence.Repositories;

public class PaymentScheduleRepository(BillingServiceDbContext context) : IPaymentScheduleRepository
{
    public async Task<PaymentSchedule?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await context.PaymentSchedules.FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<List<PaymentSchedule>> GetPendingSchedulesAsync(CancellationToken ct = default)
        => await context.PaymentSchedules
            .Where(p => p.Status == "Pending" && p.ScheduledDate <= DateTimeOffset.UtcNow)
            .ToListAsync(ct);

    public async Task AddAsync(PaymentSchedule schedule, CancellationToken ct = default)
        => await context.PaymentSchedules.AddAsync(schedule, ct);

    public async Task SaveChangesAsync(CancellationToken ct = default)
        => await context.SaveChangesAsync(ct);
}