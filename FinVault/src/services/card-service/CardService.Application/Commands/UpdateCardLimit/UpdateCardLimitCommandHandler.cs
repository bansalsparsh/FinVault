using CardService.Domain.Interfaces;
using MediatR;

namespace CardService.Application.Commands.UpdateCardLimit;

public class UpdateCardLimitCommandHandler(
    ICreditCardRepository cardRepository
) : IRequestHandler<UpdateCardLimitCommand, Unit>
{
    public async Task<Unit> Handle(UpdateCardLimitCommand command, CancellationToken ct)
    {
        var card = await cardRepository.GetByIdAsync(command.CardId, ct);
        if (card is null || card.UserId != command.UserId)
            throw new KeyNotFoundException("Card not found.");

        card.UpdateLimit(command.NewLimit);
        await cardRepository.SaveChangesAsync(ct);

        return Unit.Value;
    }
}