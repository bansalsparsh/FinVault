using BC = BCrypt.Net.BCrypt;
using FinVault.Shared.Contracts.Identity.Responses;
using IdentityService.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;
using DomainRefreshToken = IdentityService.Domain.Entities.RefreshToken;

namespace IdentityService.Application.Commands.LoginUser;

public class LoginUserCommandHandler(
    IUserRepository userRepository,
    IRefreshTokenRepository refreshTokenRepository,
    IJwtTokenService jwtTokenService,
    ILogger<LoginUserCommandHandler> logger
) : IRequestHandler<LoginUserCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(LoginUserCommand command, CancellationToken ct)
    {
        logger.LogInformation("Login attempt for {Email}", command.Email);

        var user = await userRepository.GetByEmailAsync(command.Email, ct);
        if (user is null)
        {
            logger.LogWarning("Login failed — user {Email} not found", command.Email);
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        if (!user.IsActive)
        {
            logger.LogWarning("Login failed — user {UserId} is deactivated", user.Id);
            throw new UnauthorizedAccessException("Account is deactivated.");
        }

        var isValidPassword = BC.Verify(command.Password, user.PasswordHash);
        if (!isValidPassword)
        {
            logger.LogWarning("Login failed — invalid password for {Email}", command.Email);
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        var accessToken = jwtTokenService.GenerateAccessToken(user);
        var rawRefreshToken = jwtTokenService.GenerateRefreshToken();
        var hashedToken = BC.HashPassword(rawRefreshToken, 12);

        var refreshToken = DomainRefreshToken.Create(user.Id, hashedToken);
        await refreshTokenRepository.AddAsync(refreshToken, ct);
        await refreshTokenRepository.SaveChangesAsync(ct);

        logger.LogInformation("User {UserId} logged in successfully", user.Id);

        return new AuthResponse
        {
            AccessToken = accessToken,
            RefreshToken = rawRefreshToken,
            Email = user.Email,
            FirstName = user.FirstName,
            Role = user.Role
        };
    }
}