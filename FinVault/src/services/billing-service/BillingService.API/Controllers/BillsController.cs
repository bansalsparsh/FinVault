using BillingService.Application.Commands.GenerateBill;
using BillingService.Application.Queries.GetBillById;
using BillingService.Application.Queries.GetBills;
using BillingService.Application.Queries.GetUpcomingBills;
using BillingService.Application.Queries.GetSpendingSummary;
using FinVault.Shared.Contracts.Billing.Requests;
using FinVault.Shared.Contracts.Billing.Responses;
using FinVault.Shared.Contracts.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BillingService.API.Controllers;

[ApiController]
[Route("api/billing/bills")]
[Authorize]
public class BillsController(IMediator mediator) : ControllerBase
{
    private Guid GetUserId() =>
        Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<BillResponse>>>> GetBills(CancellationToken ct)
    {
        var query = new GetBillsQuery(GetUserId());
        var result = await mediator.Send(query, ct);
        return Ok(ApiResponse<List<BillResponse>>.Ok(result));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<BillResponse>>> GetBillById(
        Guid id, CancellationToken ct)
    {
        var query = new GetBillByIdQuery(id, GetUserId());
        var result = await mediator.Send(query, ct);
        return Ok(ApiResponse<BillResponse>.Ok(result));
    }

    [HttpGet("upcoming")]
    public async Task<ActionResult<ApiResponse<List<BillResponse>>>> GetUpcomingBills(
        CancellationToken ct)
    {
        var query = new GetUpcomingBillsQuery(GetUserId());
        var result = await mediator.Send(query, ct);
        return Ok(ApiResponse<List<BillResponse>>.Ok(result));
    }

    [HttpGet("summary")]
    public async Task<ActionResult<ApiResponse<List<BillSummaryResponse>>>> GetSpendingSummary(
        CancellationToken ct)
    {
        var query = new GetSpendingSummaryQuery(GetUserId());
        var result = await mediator.Send(query, ct);
        return Ok(ApiResponse<List<BillSummaryResponse>>.Ok(result));
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<BillResponse>>> GenerateBill(
    [FromBody] GenerateBillRequest request, CancellationToken ct)
    {
        var command = new GenerateBillCommand(
            GetUserId(),
            request.CardId,
            request.TotalAmount,
            request.DueDate,
            request.BillingMonth);

        var result = await mediator.Send(command, ct);
        return Ok(ApiResponse<BillResponse>.Ok(result));
    }
}