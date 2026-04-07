using IdentityService.Domain.Interfaces;
using MediatR;

namespace IdentityService.Application.Commands.VerifyEmail;

public class VerifyEmailCommandHandler(
    IUserRepository userRepository
) : IRequestHandler<VerifyEmailCommand, Unit>
{
    public async Task<Unit> Handle(VerifyEmailCommand command, CancellationToken ct)
    {
        var user = await userRepository.GetByIdAsync(command.UserId, ct);
        if (user is null)
            throw new KeyNotFoundException("User not found.");

        user.VerifyEmail();
        await userRepository.SaveChangesAsync(ct);

        return Unit.Value;
    }
}