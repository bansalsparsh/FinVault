using MediatR;

namespace IdentityService.Application.Commands.SendOTP;

public record SendOTPCommand(
    Guid UserId,
    string Purpose
) : IRequest<Unit>;