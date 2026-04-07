using MediatR;

namespace IdentityService.Application.Commands.ResetPassword;

public record ResetPasswordCommand(
    Guid UserId,
    string NewPassword
) : IRequest<Unit>;