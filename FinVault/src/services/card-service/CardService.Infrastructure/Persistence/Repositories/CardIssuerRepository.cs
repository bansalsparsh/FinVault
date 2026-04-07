using CardService.Domain.Entities;
using CardService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CardService.Infrastructure.Persistence.Repositories;

public class CardIssuerRepository(CardServiceDbContext context) : ICardIssuerRepository
{
    public async Task<CardIssuer?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await context.CardIssuers.FirstOrDefaultAsync(i => i.Id == id, ct);

    public async Task<List<CardIssuer>> GetAllAsync(CancellationToken ct = default)
        => await context.CardIssuers.ToListAsync(ct);

    public async Task SaveChangesAsync(CancellationToken ct = default)
        => await context.SaveChangesAsync(ct);
}