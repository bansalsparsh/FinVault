using MediatR;

namespace IdentityService.Application.Commands.VerifyOTP;

public record VerifyOTPCommand(
    Guid UserId,
    string Code,
    string Purpose
) : IRequest<bool>;