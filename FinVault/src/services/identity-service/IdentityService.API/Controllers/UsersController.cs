using FinVault.Shared.Contracts.Common;
using FinVault.Shared.Contracts.Identity.Responses;
using IdentityService.Application.Queries.GetUserProfile;
using IdentityService.Application.Queries.GetUserById;
using IdentityService.Application.Queries.GetActiveSessions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IdentityService.API.Controllers;

[ApiController]
[Route("api/identity/users")]
[Authorize]
public class UsersController(IMediator mediator) : ControllerBase
{
    [HttpGet("profile")]
    public async Task<ActionResult<ApiResponse<UserProfileResponse>>> GetProfile(
        CancellationToken ct)
    {
        var userId = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var query = new GetUserProfileQuery(userId);
        var result = await mediator.Send(query, ct);
        return Ok(ApiResponse<UserProfileResponse>.Ok(result));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<UserProfileResponse>>> GetById(
        Guid id, CancellationToken ct)
    {
        var query = new GetUserByIdQuery(id);
        var result = await mediator.Send(query, ct);
        return Ok(ApiResponse<UserProfileResponse>.Ok(result));
    }

    [HttpGet("sessions")]
    public async Task<ActionResult<ApiResponse<List<string>>>> GetActiveSessions(
        CancellationToken ct)
    {
        var userId = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        var query = new GetActiveSessionsQuery(userId);
        var result = await mediator.Send(query, ct);
        return Ok(ApiResponse<List<string>>.Ok(result));
    }
}