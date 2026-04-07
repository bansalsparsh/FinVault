using MediatR;

namespace CardService.Application.Commands.UpdateCardLimit;

public record UpdateCardLimitCommand(
    Guid CardId,
    Guid UserId,
    decimal NewLimit
) : IRequest<Unit>;