using BC = BCrypt.Net.BCrypt;
using IdentityService.Domain.Interfaces;
using MediatR;

namespace IdentityService.Application.Commands.ResetPassword;

public class ResetPasswordCommandHandler(
    IUserRepository userRepository,
    IRefreshTokenRepository refreshTokenRepository,
    IPasswordResetRequestedPublisher passwordResetRequestedPublisher
) : IRequestHandler<ResetPasswordCommand, Unit>
{
    public async Task<Unit> Handle(ResetPasswordCommand command, CancellationToken ct)
    {
        var user = await userRepository.GetByIdAsync(command.UserId, ct);
        if (user is null)
            throw new KeyNotFoundException("User not found.");

        var newHash = BC.HashPassword(command.NewPassword, 12);
        user.UpdatePasswordHash(newHash);

        await refreshTokenRepository.RevokeAllForUserAsync(user.Id, ct);
        await userRepository.SaveChangesAsync(ct);

        await passwordResetRequestedPublisher.PublishAsync(user.Id, user.Email, ct);

        return Unit.Value;
    }
}