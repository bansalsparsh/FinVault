using CardService.Domain.Interfaces;
using MediatR;

namespace CardService.Application.Commands.VerifyCard;

public class VerifyCardCommandHandler(
    ICreditCardRepository cardRepository
) : IRequestHandler<VerifyCardCommand, Unit>
{
    public async Task<Unit> Handle(VerifyCardCommand command, CancellationToken ct)
    {
        var card = await cardRepository.GetByIdAsync(command.CardId, ct);
        if (card is null || card.UserId != command.UserId)
            throw new KeyNotFoundException("Card not found.");

        card.Verify();
        await cardRepository.SaveChangesAsync(ct);

        return Unit.Value;
    }
}