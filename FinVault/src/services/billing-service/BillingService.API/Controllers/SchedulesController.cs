using BillingService.Application.Commands.CancelSchedule;
using BillingService.Application.Commands.SchedulePayment;
using FinVault.Shared.Contracts.Billing.Requests;
using FinVault.Shared.Contracts.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BillingService.API.Controllers;

[ApiController]
[Route("api/billing/schedules")]
[Authorize]
public class SchedulesController(IMediator mediator) : ControllerBase
{
    private Guid GetUserId() =>
        Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    [HttpPost]
    public async Task<ActionResult<ApiResponse<string>>> SchedulePayment(
        [FromBody] SchedulePaymentRequest request, CancellationToken ct)
    {
        var command = new SchedulePaymentCommand(
            request.BillId,
            GetUserId(),
            request.Amount,
            request.ScheduledDate);

        await mediator.Send(command, ct);
        return Ok(ApiResponse<string>.Ok("Payment scheduled successfully."));
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<string>>> CancelSchedule(
        Guid id, CancellationToken ct)
    {
        var command = new CancelScheduleCommand(id, GetUserId());
        await mediator.Send(command, ct);
        return Ok(ApiResponse<string>.Ok("Schedule cancelled successfully."));
    }
}