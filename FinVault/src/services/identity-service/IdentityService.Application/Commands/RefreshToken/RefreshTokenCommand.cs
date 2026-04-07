using MediatR;
using FinVault.Shared.Contracts.Identity.Responses;

namespace IdentityService.Application.Commands.RefreshToken;

public record RefreshTokenCommand(
    string Token
) : IRequest<AuthResponse>;