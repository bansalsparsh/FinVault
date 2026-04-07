using IdentityService.Domain.Entities;
using IdentityService.Domain.Interfaces;
using MediatR;

namespace IdentityService.Application.Commands.SendOTP;

public class SendOTPCommandHandler(
    IOTPCodeRepository otpRepository,
    IUserRepository userRepository,
    IOTPService otpService
) : IRequestHandler<SendOTPCommand, Unit>
{
    public async Task<Unit> Handle(SendOTPCommand command, CancellationToken ct)
    {
        var user = await userRepository.GetByIdAsync(command.UserId, ct);
        if (user is null)
            throw new KeyNotFoundException("User not found.");

        var rawCode = otpService.GenerateCode();
        var codeHash = otpService.HashCode(rawCode);

        var otp = OTPCode.Create(user.Id, codeHash, command.Purpose);
        await otpRepository.AddAsync(otp, ct);
        await otpRepository.SaveChangesAsync(ct);

        await otpService.SendAsync(user.Email, rawCode, command.Purpose, ct);

        return Unit.Value;
    }
}