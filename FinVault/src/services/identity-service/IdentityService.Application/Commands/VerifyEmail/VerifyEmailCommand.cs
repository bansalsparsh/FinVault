using MediatR;

namespace IdentityService.Application.Commands.VerifyEmail;

public record VerifyEmailCommand(
    Guid UserId
) : IRequest<Unit>;