namespace IdentityService.Domain.Interfaces;

public interface IUserRegisteredPublisher
{
    Task PublishAsync(Guid userId, string email, string firstName, CancellationToken ct = default);
}