using CardService.Domain.Interfaces;
using FinVault.Shared.Contracts.Card.Responses;
using MediatR;

namespace CardService.Application.Queries.GetCards;

public class GetCardsQueryHandler(
    ICreditCardRepository cardRepository,
    ICardIssuerRepository issuerRepository
) : IRequestHandler<GetCardsQuery, List<CardResponse>>
{
    public async Task<List<CardResponse>> Handle(GetCardsQuery query, CancellationToken ct)
    {
        var cards = await cardRepository.GetByUserIdAsync(query.UserId, ct);
        var issuers = await issuerRepository.GetAllAsync(ct);

        return cards.Select(card =>
        {
            var issuer = issuers.FirstOrDefault(i => i.Id == card.IssuerId);
            return new CardResponse
            {
                Id = card.Id,
                UserId = card.UserId,
                MaskedNumber = card.MaskedNumber,
                CardholderName = card.CardholderName,
                ExpiryMonth = card.ExpiryMonth,
                ExpiryYear = card.ExpiryYear,
                IssuerName = issuer?.Name ?? "Unknown",
                CreditLimit = card.CreditLimit,
                OutstandingBalance = card.OutstandingBalance,
                BillingCycleStartDay = card.BillingCycleStartDay,
                IsDefault = card.IsDefault,
                IsVerified = card.IsVerified,
                CreatedAt = card.CreatedAt
            };
        }).ToList();
    }
}