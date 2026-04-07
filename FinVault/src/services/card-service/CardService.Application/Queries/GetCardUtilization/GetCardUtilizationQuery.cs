using MediatR;
using FinVault.Shared.Contracts.Card.Responses;

namespace CardService.Application.Queries.GetCardUtilization;

public record GetCardUtilizationQuery(
    Guid UserId
) : IRequest<List<CardSummaryResponse>>;