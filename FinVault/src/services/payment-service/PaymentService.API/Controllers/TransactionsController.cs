using FinVault.Shared.Contracts.Common;
using FinVault.Shared.Contracts.Payment.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PaymentService.Application.Queries.GetTransactions;
using System.Security.Claims;

namespace PaymentService.API.Controllers;

[ApiController]
[Route("api/payments/transactions")]
[Authorize]
public class TransactionsController(IMediator mediator) : ControllerBase
{
    private Guid GetUserId() =>
        Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<TransactionResponse>>>> GetTransactions(
        CancellationToken ct)
    {
        var query = new GetTransactionsQuery(GetUserId());
        var result = await mediator.Send(query, ct);
        return Ok(ApiResponse<List<TransactionResponse>>.Ok(result));
    }
}