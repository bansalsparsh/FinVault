using FinVault.Shared.Contracts.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NotificationService.Application.Queries.GetNotificationLogs;
using NotificationService.Domain.Entities;
using System.Security.Claims;

namespace NotificationService.API.Controllers;

[ApiController]
[Route("api/notify/notifications")]
[Authorize]
public class NotificationsController(IMediator mediator) : ControllerBase
{
    private Guid GetUserId() =>
        Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<NotificationLog>>>> GetNotificationLogs(
        CancellationToken ct)
    {
        var query = new GetNotificationLogsQuery(GetUserId());
        var result = await mediator.Send(query, ct);
        return Ok(ApiResponse<List<NotificationLog>>.Ok(result));
    }
}