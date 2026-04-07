namespace IdentityService.Domain.Events;

public record PasswordResetRequestedDomainEvent(
    Guid UserId,
    string Email
);