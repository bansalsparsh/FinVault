using FinVault.Shared.Contracts.Identity.Events;
using IdentityService.Domain.Interfaces;
using MassTransit;

namespace IdentityService.Infrastructure.Messaging.Publishers;

public class PasswordResetRequestedPublisher(IPublishEndpoint publishEndpoint) : IPasswordResetRequestedPublisher
{
    public async Task PublishAsync(Guid userId, string email, CancellationToken ct = default)
    {
        await publishEndpoint.Publish(new PasswordResetRequestedEvent(
            UserId: userId,
            Email: email,
            CorrelationId: Guid.NewGuid()
        ), ct);
    }
}