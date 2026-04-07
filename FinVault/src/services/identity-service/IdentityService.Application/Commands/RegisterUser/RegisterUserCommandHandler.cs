using BC = BCrypt.Net.BCrypt;
using IdentityService.Domain.Entities;
using IdentityService.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace IdentityService.Application.Commands.RegisterUser;

public class RegisterUserCommandHandler(
    IUserRepository userRepository,
    IUserRegisteredPublisher userRegisteredPublisher,
    ILogger<RegisterUserCommandHandler> logger
) : IRequestHandler<RegisterUserCommand, Unit>
{
    public async Task<Unit> Handle(RegisterUserCommand command, CancellationToken ct)
    {
        logger.LogInformation("Registering user with email {Email}", command.Email);

        var exists = await userRepository.ExistsAsync(command.Email, ct);
        if (exists)
        {
            logger.LogWarning("Registration failed — email {Email} already exists", command.Email);
            throw new InvalidOperationException("Email already registered.");
        }

        var passwordHash = BC.HashPassword(command.Password, 12);
        var user = User.Create(command.Email, passwordHash, command.FirstName, command.LastName);

        await userRepository.AddAsync(user, ct);
        await userRepository.SaveChangesAsync(ct);

        logger.LogInformation("User {UserId} registered successfully", user.Id);

        await userRegisteredPublisher.PublishAsync(user.Id, user.Email, user.FirstName, ct);

        return Unit.Value;
    }
}