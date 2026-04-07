using BillingService.Domain.Entities;

namespace BillingService.Domain.Interfaces;

public interface IPaymentScheduleRepository
{
    Task<PaymentSchedule?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<PaymentSchedule>> GetPendingSchedulesAsync(CancellationToken ct = default);
    Task AddAsync(PaymentSchedule schedule, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}