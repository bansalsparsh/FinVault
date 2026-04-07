using CardService.Domain.Entities;
using CardService.Domain.Interfaces;
using FinVault.Shared.Contracts.Card.Responses;
using MediatR;

namespace CardService.Application.Commands.AddCard;

public class AddCardCommandHandler(ICreditCardRepository cardRepository, ICardIssuerRepository issuerRepository,
    ICardAddedPublisher cardAddedPublisher
) : IRequestHandler<AddCardCommand, CardResponse>
{
    public async Task<CardResponse> Handle(AddCardCommand command, CancellationToken ct)
    {
        var existingCards = await cardRepository.GetByUserIdAsync(command.UserId, ct);
        var isDuplicate = existingCards.Any(c => c.MaskedNumber == command.MaskedNumber);
        if (isDuplicate)
            throw new InvalidOperationException("This card is already added.");

        var issuers = await issuerRepository.GetAllAsync(ct);
        var issuer = issuers.FirstOrDefault(i => i.MatchesBin(command.MaskedNumber));

        if (issuer is null)
            throw new InvalidOperationException("Card issuer could not be detected.");

        var card = CreditCard.Create(
            command.UserId,
            command.MaskedNumber,
            command.CardholderName,
            command.ExpiryMonth,
            command.ExpiryYear,
            issuer.Id,
            command.CreditLimit,
            command.BillingCycleStartDay
        );

        await cardRepository.AddAsync(card, ct);
        await cardRepository.SaveChangesAsync(ct);

        await cardAddedPublisher.PublishAsync(card.Id, card.UserId, card.MaskedNumber, ct);

        return new CardResponse
        {
            Id = card.Id,
            UserId = card.UserId,
            MaskedNumber = card.MaskedNumber,
            CardholderName = card.CardholderName,
            ExpiryMonth = card.ExpiryMonth,
            ExpiryYear = card.ExpiryYear,
            IssuerName = issuer.Name,
            CreditLimit = card.CreditLimit,
            OutstandingBalance = card.OutstandingBalance,
            BillingCycleStartDay = card.BillingCycleStartDay,
            IsDefault = card.IsDefault,
            IsVerified = card.IsVerified,
            CreatedAt = card.CreatedAt
        };
    }
}