namespace IdentityService.Domain.Interfaces;

public interface IPasswordResetRequestedPublisher
{
    Task PublishAsync(Guid userId, string email, CancellationToken ct = default);
}