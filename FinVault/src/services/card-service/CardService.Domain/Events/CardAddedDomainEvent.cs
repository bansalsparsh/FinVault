namespace CardService.Domain.Events;

public record CardAddedDomainEvent(
    Guid CardId,
    Guid UserId,
    string MaskedNumber
);