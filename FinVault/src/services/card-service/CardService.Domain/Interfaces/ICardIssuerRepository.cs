using CardService.Domain.Entities;

namespace CardService.Domain.Interfaces;

public interface ICardIssuerRepository
{
    Task<CardIssuer?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<CardIssuer>> GetAllAsync(CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}