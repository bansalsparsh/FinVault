using FinVault.Shared.Contracts.Common;
using FinVault.Shared.Contracts.Payment.Requests;
using FinVault.Shared.Contracts.Payment.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaymentService.Application.Commands.CompletePayment;
using PaymentService.Application.Commands.InitiatePayment;
using PaymentService.Application.Commands.ReversePayment;
using PaymentService.Application.Queries.GetPaymentById;
using PaymentService.Application.Queries.GetPayments;
using PaymentService.Application.Queries.GetRiskScore;
using System.Security.Claims;

namespace PaymentService.API.Controllers;

[ApiController]
[Route("api/payments")]
[Authorize]
public class PaymentsController(IMediator mediator) : ControllerBase
{
    private Guid GetUserId() =>
        Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<PaymentResponse>>>> GetPayments(
        CancellationToken ct)
    {
        var query = new GetPaymentsQuery(GetUserId());
        var result = await mediator.Send(query, ct);
        return Ok(ApiResponse<List<PaymentResponse>>.Ok(result));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<PaymentResponse>>> GetPaymentById(
        Guid id, CancellationToken ct)
    {
        var query = new GetPaymentByIdQuery(id, GetUserId());
        var result = await mediator.Send(query, ct);
        return Ok(ApiResponse<PaymentResponse>.Ok(result));
    }

    [HttpGet("{id}/risk-score")]
    public async Task<ActionResult<ApiResponse<GetRiskScoreResult>>> GetRiskScore(
        Guid id, CancellationToken ct)
    {
        var query = new GetRiskScoreQuery(id, GetUserId());
        var result = await mediator.Send(query, ct);
        return Ok(ApiResponse<GetRiskScoreResult>.Ok(result));
    }

    [HttpPost("initiate")]
    public async Task<ActionResult<ApiResponse<PaymentResponse>>> InitiatePayment(
        [FromBody] InitiatePaymentRequest request, CancellationToken ct)
    {
        var command = new InitiatePaymentCommand(
            GetUserId(),
            request.CardId,
            request.BillId,
            request.Amount,
            request.PaymentType);

        var result = await mediator.Send(command, ct);
        return Ok(ApiResponse<PaymentResponse>.Ok(result));
    }

    [HttpPost("{id}/complete")]
    public async Task<ActionResult<ApiResponse<PaymentResponse>>> CompletePayment(
        Guid id, CancellationToken ct)
    {
        var command = new CompletePaymentCommand(id, GetUserId());
        var result = await mediator.Send(command, ct);
        return Ok(ApiResponse<PaymentResponse>.Ok(result));
    }

    [HttpPost("{id}/reverse")]
    public async Task<ActionResult<ApiResponse<string>>> ReversePayment(
        Guid id, [FromBody] string reason, CancellationToken ct)
    {
        var command = new ReversePaymentCommand(id, GetUserId(), reason);
        await mediator.Send(command, ct);
        return Ok(ApiResponse<string>.Ok("Payment reversed successfully."));
    }
}