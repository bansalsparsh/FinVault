namespace CardService.Domain.Events;

public record CardExpirySoonDomainEvent(
    Guid CardId,
    Guid UserId,
    string MaskedNumber,
    int ExpiryMonth,
    int ExpiryYear
);