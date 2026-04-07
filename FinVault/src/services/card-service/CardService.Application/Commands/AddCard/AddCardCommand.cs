using MediatR;
using FinVault.Shared.Contracts.Card.Responses;

namespace CardService.Application.Commands.AddCard;

public record AddCardCommand(
    Guid UserId,
    string MaskedNumber,
    string CardholderName,
    int ExpiryMonth,
    int ExpiryYear,
    decimal CreditLimit,
    int BillingCycleStartDay
) : IRequest<CardResponse>;