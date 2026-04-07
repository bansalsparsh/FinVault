using FinVault.Shared.Contracts.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NotificationService.Application.Queries.GetAuditLogs;
using NotificationService.Domain.Entities;
using System.Security.Claims;

namespace NotificationService.API.Controllers;

[ApiController]
[Route("api/notify/audit")]
[Authorize]
public class AuditController(IMediator mediator) : ControllerBase
{
    private Guid GetUserId() =>
        Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<AuditLog>>>> GetAuditLogs(
        [FromQuery] string? entityType, CancellationToken ct)
    {
        var query = new GetAuditLogsQuery(GetUserId(), entityType);
        var result = await mediator.Send(query, ct);
        return Ok(ApiResponse<List<AuditLog>>.Ok(result));
    }
}