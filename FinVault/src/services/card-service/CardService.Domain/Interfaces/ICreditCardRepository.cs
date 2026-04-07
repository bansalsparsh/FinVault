using CardService.Domain.Entities;

namespace CardService.Domain.Interfaces;

public interface ICreditCardRepository
{
    Task<CreditCard?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<List<CreditCard>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task<CreditCard?> GetDefaultCardAsync(Guid userId, CancellationToken ct = default);
    Task AddAsync(CreditCard card, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}