using CardService.Domain.Interfaces;
using MediatR;

namespace CardService.Application.Commands.SetDefaultCard;

public class SetDefaultCardCommandHandler(
    ICreditCardRepository cardRepository
) : IRequestHandler<SetDefaultCardCommand, Unit>
{
    public async Task<Unit> Handle(SetDefaultCardCommand command, CancellationToken ct)
    {
        var cards = await cardRepository.GetByUserIdAsync(command.UserId, ct);

        var currentDefault = cards.FirstOrDefault(c => c.IsDefault);
        currentDefault?.RemoveDefault();

        var newDefault = cards.FirstOrDefault(c => c.Id == command.CardId);
        if (newDefault is null)
            throw new KeyNotFoundException("Card not found.");

        newDefault.SetAsDefault();
        await cardRepository.SaveChangesAsync(ct);

        return Unit.Value;
    }
}