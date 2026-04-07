using CardService.Domain.Entities;
using CardService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CardService.Infrastructure.Persistence.Repositories;

public class CreditCardRepository(CardServiceDbContext context) : ICreditCardRepository
{
    public async Task<CreditCard?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await context.CreditCards
            .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted, ct);

    public async Task<List<CreditCard>> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
        => await context.CreditCards
            .Where(c => c.UserId == userId && !c.IsDeleted)
            .ToListAsync(ct);

    public async Task<CreditCard?> GetDefaultCardAsync(Guid userId, CancellationToken ct = default)
        => await context.CreditCards
            .FirstOrDefaultAsync(c => c.UserId == userId && c.IsDefault && !c.IsDeleted, ct);

    public async Task AddAsync(CreditCard card, CancellationToken ct = default)
        => await context.CreditCards.AddAsync(card, ct);

    public async Task SaveChangesAsync(CancellationToken ct = default)
        => await context.SaveChangesAsync(ct);
}