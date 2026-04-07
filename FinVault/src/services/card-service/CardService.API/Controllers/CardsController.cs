using CardService.Application.Commands.AddCard;
using CardService.Application.Commands.RemoveCard;
using CardService.Application.Commands.SetDefaultCard;
using CardService.Application.Commands.UpdateCardLimit;
using CardService.Application.Commands.VerifyCard;
using CardService.Application.Queries.GetCardById;
using CardService.Application.Queries.GetCards;
using CardService.Application.Queries.GetCardUtilization;
using FinVault.Shared.Contracts.Card.Requests;
using FinVault.Shared.Contracts.Card.Responses;
using FinVault.Shared.Contracts.Common;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CardService.API.Controllers;

[ApiController]
[Route("api/cards")]
[Authorize]
public class CardsController(IMediator mediator) : ControllerBase
{
    private Guid GetUserId() => Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    [HttpGet("GetCards")]
    public async Task<ActionResult<ApiResponse<List<CardResponse>>>> GetCards(CancellationToken ct)
    {
        var query = new GetCardsQuery(GetUserId());
        var result = await mediator.Send(query, ct);
        return Ok(ApiResponse<List<CardResponse>>.Ok(result));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<CardResponse>>> GetCardById(
        Guid id, CancellationToken ct)
    {
        var query = new GetCardByIdQuery(id, GetUserId());
        var result = await mediator.Send(query, ct);
        return Ok(ApiResponse<CardResponse>.Ok(result));
    }

    [HttpGet("utilization")]
    public async Task<ActionResult<ApiResponse<List<CardSummaryResponse>>>> GetUtilization(CancellationToken ct)
    {
        var query = new GetCardUtilizationQuery(GetUserId());
        var result = await mediator.Send(query, ct);
        return Ok(ApiResponse<List<CardSummaryResponse>>.Ok(result));
    }

    [HttpPost("AddCards")]
    public async Task<ActionResult<ApiResponse<CardResponse>>> AddCard([FromBody] AddCardRequest request, CancellationToken ct)
    {
        var command = new AddCardCommand(
            GetUserId(),
            request.MaskedNumber,
            request.CardholderName,
            request.ExpiryMonth,
            request.ExpiryYear,
            request.CreditLimit,
            request.BillingCycleStartDay);

        var result = await mediator.Send(command, ct);
        return Ok(ApiResponse<CardResponse>.Ok(result));
    }

    [HttpDelete("DeleteCards")]
    public async Task<ActionResult<ApiResponse<string>>> RemoveCard(
        Guid id, CancellationToken ct)
    {
        var command = new RemoveCardCommand(id, GetUserId());
        await mediator.Send(command, ct);
        return Ok(ApiResponse<string>.Ok("Card removed successfully."));
    }

    [HttpPut("{id}/default")]
    public async Task<ActionResult<ApiResponse<string>>> SetDefault(Guid id, CancellationToken ct)
    {
        var command = new SetDefaultCardCommand(id, GetUserId());
        await mediator.Send(command, ct);
        return Ok(ApiResponse<string>.Ok("Default card updated."));
    }

    [HttpPut("{id}/verify")]
    public async Task<ActionResult<ApiResponse<string>>> VerifyCard(Guid id, CancellationToken ct)
    {
        var command = new VerifyCardCommand(id, GetUserId());
        await mediator.Send(command, ct);
        return Ok(ApiResponse<string>.Ok("Card verified successfully."));
    }

    [HttpPut("{id}/limit")]
    public async Task<ActionResult<ApiResponse<string>>> UpdateLimit(
        Guid id, [FromBody] UpdateCardLimitRequest request, CancellationToken ct)
    {
        var command = new UpdateCardLimitCommand(id, GetUserId(), request.NewLimit);
        await mediator.Send(command, ct);
        return Ok(ApiResponse<string>.Ok("Credit limit updated."));
    }
}