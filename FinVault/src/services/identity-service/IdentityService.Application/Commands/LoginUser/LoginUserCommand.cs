using MediatR;
using FinVault.Shared.Contracts.Identity.Responses;

namespace IdentityService.Application.Commands.LoginUser;

public record LoginUserCommand(
    string Email,
    string Password
) : IRequest<AuthResponse>;