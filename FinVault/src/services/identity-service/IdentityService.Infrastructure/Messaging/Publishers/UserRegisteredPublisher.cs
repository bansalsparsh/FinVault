using FinVault.Shared.Contracts.Identity.Events;
using IdentityService.Domain.Interfaces;
using MassTransit;

namespace IdentityService.Infrastructure.Messaging.Publishers;

public class UserRegisteredPublisher(IPublishEndpoint publishEndpoint) : IUserRegisteredPublisher
{
    public async Task PublishAsync(Guid userId, string email, string firstName, CancellationToken ct = default)
    {
        await publishEndpoint.Publish(new UserRegisteredEvent(
            UserId: userId,
            Email: email,
            FirstName: firstName,
            CorrelationId: Guid.NewGuid()
        ), ct);
    }
}