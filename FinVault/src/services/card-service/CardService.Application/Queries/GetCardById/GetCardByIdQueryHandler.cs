using CardService.Domain.Interfaces;
using FinVault.Shared.Contracts.Card.Responses;
using MediatR;

namespace CardService.Application.Queries.GetCardById;

public class GetCardByIdQueryHandler(
    ICreditCardRepository cardRepository,
    ICardIssuerRepository issuerRepository
) : IRequestHandler<GetCardByIdQuery, CardResponse>
{
    public async Task<CardResponse> Handle(GetCardByIdQuery query, CancellationToken ct)
    {
        var card = await cardRepository.GetByIdAsync(query.CardId, ct);
        if (card is null || card.UserId != query.UserId)
            throw new KeyNotFoundException("Card not found.");

        var issuers = await issuerRepository.GetAllAsync(ct);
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
    }
}