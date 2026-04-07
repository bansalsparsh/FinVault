using MediatR;

namespace CardService.Application.Commands.RemoveCard;

public record RemoveCardCommand(
    Guid CardId,
    Guid UserId
) : IRequest<Unit>;