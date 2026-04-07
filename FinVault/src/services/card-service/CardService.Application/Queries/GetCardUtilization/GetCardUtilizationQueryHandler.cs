using CardService.Domain.Interfaces;
using FinVault.Shared.Contracts.Card.Responses;
using MediatR;

namespace CardService.Application.Queries.GetCardUtilization;

public class GetCardUtilizationQueryHandler(
    ICreditCardRepository cardRepository,
    ICardIssuerRepository issuerRepository
) : IRequestHandler<GetCardUtilizationQuery, List<CardSummaryResponse>>
{
    public async Task<List<CardSummaryResponse>> Handle(GetCardUtilizationQuery query, CancellationToken ct)
    {
        var cards = await cardRepository.GetByUserIdAsync(query.UserId, ct);
        var issuers = await issuerRepository.GetAllAsync(ct);

        return cards.Select(card =>
        {
            var issuer = issuers.FirstOrDefault(i => i.Id == card.IssuerId);
            var utilization = card.CreditLimit > 0
                ? (card.OutstandingBalance / card.CreditLimit) * 100
                : 0;

            return new CardSummaryResponse
            {
                Id = card.Id,
                MaskedNumber = card.MaskedNumber,
                IssuerName = issuer?.Name ?? "Unknown",
                OutstandingBalance = card.OutstandingBalance,
                CreditLimit = card.CreditLimit,
                IsDefault = card.IsDefault,
                UtilizationPercent = utilization
            };
        }).ToList();
    }
}