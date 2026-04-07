using BC = BCrypt.Net.BCrypt;
using FinVault.Shared.Contracts.Identity.Responses;
using IdentityService.Domain.Interfaces;
using MediatR;
using DomainRefreshToken = IdentityService.Domain.Entities.RefreshToken;

namespace IdentityService.Application.Commands.RefreshToken;

public class RefreshTokenCommandHandler(
    IRefreshTokenRepository refreshTokenRepository,
    IUserRepository userRepository,
    IJwtTokenService jwtTokenService
) : IRequestHandler<RefreshTokenCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(RefreshTokenCommand command, CancellationToken ct)
    {
        var tokens = await refreshTokenRepository.GetActiveSessionsAsync(Guid.Empty, ct);
        var existing = tokens.FirstOrDefault(t => BC.Verify(command.Token, t.Token));

        if (existing is null || !existing.IsValid())
            throw new UnauthorizedAccessException("Invalid or expired refresh token.");

        var user = await userRepository.GetByIdAsync(existing.UserId, ct);
        if (user is null || !user.IsActive)
            throw new UnauthorizedAccessException("User not found or deactivated.");

        existing.Revoke();

        var newAccessToken = jwtTokenService.GenerateAccessToken(user);
        var newRawRefreshToken = jwtTokenService.GenerateRefreshToken();
        var newHashedToken = BC.HashPassword(newRawRefreshToken, 12);

        var newRefreshToken = DomainRefreshToken.Create(user.Id, newHashedToken);
        await refreshTokenRepository.AddAsync(newRefreshToken, ct);
        await refreshTokenRepository.SaveChangesAsync(ct);

        return new AuthResponse
        {
            AccessToken = newAccessToken,
            RefreshToken = newRawRefreshToken,
            Email = user.Email,
            FirstName = user.FirstName,
            Role = user.Role
        };
    }
}