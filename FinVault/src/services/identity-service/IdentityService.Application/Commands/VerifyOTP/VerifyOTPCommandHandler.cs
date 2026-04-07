using IdentityService.Domain.Interfaces;
using MediatR;

namespace IdentityService.Application.Commands.VerifyOTP;

public class VerifyOTPCommandHandler(
    IOTPCodeRepository otpRepository,
    IOTPService otpService
) : IRequestHandler<VerifyOTPCommand, bool>
{
    public async Task<bool> Handle(VerifyOTPCommand command, CancellationToken ct)
    {
        var otp = await otpRepository.GetLatestAsync(command.UserId, command.Purpose, ct);
        if (otp is null || !otp.IsValid())
            return false;

        var isMatch = otpService.VerifyCode(command.Code, otp.CodeHash);
        if (!isMatch)
            return false;

        otp.MarkUsed();
        await otpRepository.SaveChangesAsync(ct);

        return true;
    }
}