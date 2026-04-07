using CardService.Domain.Interfaces;
using MediatR;

namespace CardService.Application.Commands.RemoveCard;

public class RemoveCardCommandHandler(
    ICreditCardRepository cardRepository
) : IRequestHandler<RemoveCardCommand, Unit>
{
    public async Task<Unit> Handle(RemoveCardCommand command, CancellationToken ct)
    {
        var card = await cardRepository.GetByIdAsync(command.CardId, ct);
        if (card is null || card.UserId != command.UserId)
            throw new KeyNotFoundException("Card not found.");

        card.SoftDelete();
        await cardRepository.SaveChangesAsync(ct);

        return Unit.Value;
    }
}