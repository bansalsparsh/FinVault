namespace FinVault.Shared.Contracts.Card.Events;

public record CardExpirySoonEvent(
    Guid CardId,
    Guid UserId,
    string MaskedNumber,
    int ExpiryMonth,
    int ExpiryYear,
    Guid CorrelationId
);