namespace FinVault.Shared.Contracts.Identity.Events;

public record UserRegisteredEvent(
    Guid UserId,
    string Email,
    string FirstName,
    Guid CorrelationId
);