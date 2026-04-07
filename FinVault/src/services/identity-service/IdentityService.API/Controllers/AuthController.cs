using FinVault.Shared.Contracts.Common;
using FinVault.Shared.Contracts.Identity.Responses;
using IdentityService.Application.Commands.LoginUser;
using IdentityService.Application.Commands.RefreshToken;
using IdentityService.Application.Commands.RegisterUser;
using IdentityService.Application.Commands.SendOTP;
using IdentityService.Application.Commands.VerifyEmail;
using IdentityService.Application.Commands.VerifyOTP;
using IdentityService.Application.Commands.ResetPassword;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using RegisterRequest = FinVault.Shared.Contracts.Identity.Requests.RegisterRequest;
using LoginRequest = FinVault.Shared.Contracts.Identity.Requests.LoginRequest;
using ResetPasswordRequest = FinVault.Shared.Contracts.Identity.Requests.ResetPasswordRequest;
using SendOTPRequest = FinVault.Shared.Contracts.Identity.Requests.SendOTPRequest;
using VerifyOtpRequest = FinVault.Shared.Contracts.Identity.Requests.VerifyOtpRequest;

namespace IdentityService.API.Controllers;

[ApiController]
[Route("api/identity/auth")]
public class AuthController(IMediator mediator) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<string>>> Register(
        [FromBody] RegisterRequest request, CancellationToken ct)
    {
        var command = new RegisterUserCommand(
            request.FirstName,
            request.LastName,
            request.Email,
            request.Password);

        await mediator.Send(command, ct);
        return Ok(ApiResponse<string>.Ok("Registration successful. Please verify your email."));
    }

    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<AuthResponse>>> Login(
        [FromBody] LoginRequest request, CancellationToken ct)
    {
        System.Diagnostics.Trace.WriteLine("***********************************************************");
        System.Diagnostics.Trace.WriteLine("Started " + DateTime.Now);
        var command = new LoginUserCommand(request.Email, request.Password);
        System.Diagnostics.Trace.WriteLine("***********************************************************");
        System.Diagnostics.Trace.WriteLine("Tokening " + DateTime.Now);
        var result = await mediator.Send(command, ct);
        return Ok(ApiResponse<AuthResponse>.Ok(result));
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<ApiResponse<AuthResponse>>> Refresh(
        [FromBody] string refreshToken, CancellationToken ct)
    {
        var command = new RefreshTokenCommand(refreshToken);
        var result = await mediator.Send(command, ct);
        return Ok(ApiResponse<AuthResponse>.Ok(result));
    }

    [HttpGet("verify-email")]
    public async Task<ActionResult<ApiResponse<string>>> VerifyEmail(
        [FromQuery] Guid userId, CancellationToken ct)
    {
        var command = new VerifyEmailCommand(userId);
        await mediator.Send(command, ct);
        return Ok(ApiResponse<string>.Ok("Email verified successfully."));
    }

    [HttpPost("send-otp")]
    public async Task<ActionResult<ApiResponse<string>>> SendOTP(
        [FromBody] SendOTPRequest request, CancellationToken ct)
    {
        var command = new SendOTPCommand(request.UserId, request.Purpose);
        await mediator.Send(command, ct);
        return Ok(ApiResponse<string>.Ok("OTP sent successfully."));
    }

    [HttpPost("verify-otp")]
    public async Task<ActionResult<ApiResponse<bool>>> VerifyOTP(
        [FromBody] VerifyOtpRequest request, CancellationToken ct)
    {
        var command = new VerifyOTPCommand(request.UserId, request.Code, request.Purpose);
        var result = await mediator.Send(command, ct);
        return Ok(ApiResponse<bool>.Ok(result));
    }

    [HttpPost("reset-password")]
    public async Task<ActionResult<ApiResponse<string>>> ResetPassword(
        [FromBody] ResetPasswordRequest request, CancellationToken ct)
    {
        var command = new ResetPasswordCommand(request.UserId, request.NewPassword);
        await mediator.Send(command, ct);
        return Ok(ApiResponse<string>.Ok("Password reset successfully."));
    }
}