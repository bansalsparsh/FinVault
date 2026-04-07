using Microsoft.EntityFrameworkCore;
using PaymentService.Domain.Entities;
using PaymentService.Domain.Interfaces;

namespace PaymentService.Infrastructure.Persistence.Repositories;

public class PaymentSagaRepository(PaymentServiceDbContext context) : IPaymentSagaRepository
{
    public async Task<PaymentSaga?> GetByPaymentIdAsync(Guid paymentId, CancellationToken ct = default)
        => await context.PaymentSagas
            .FirstOrDefaultAsync(s => s.PaymentId == paymentId, ct);

    public async Task AddAsync(PaymentSaga saga, CancellationToken ct = default)
        => await context.PaymentSagas.AddAsync(saga, ct);

    public async Task SaveChangesAsync(CancellationToken ct = default)
        => await context.SaveChangesAsync(ct);
}