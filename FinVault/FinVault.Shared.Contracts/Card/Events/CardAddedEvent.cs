namespace FinVault.Shared.Contracts.Card.Events;

public record CardAddedEvent(
    Guid CardId,
    Guid UserId,
    string MaskedNumber,
    Guid CorrelationId
);