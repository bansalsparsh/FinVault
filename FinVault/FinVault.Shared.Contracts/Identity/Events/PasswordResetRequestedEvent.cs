namespace FinVault.Shared.Contracts.Identity.Events;

public record PasswordResetRequestedEvent(
    Guid UserId,
    string Email,
    Guid CorrelationId
);