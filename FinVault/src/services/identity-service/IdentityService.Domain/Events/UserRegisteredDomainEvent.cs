namespace IdentityService.Domain.Events;

public record UserRegisteredDomainEvent(
    Guid UserId,
    string Email,
    string FirstName
);