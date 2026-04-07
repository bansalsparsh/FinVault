using MediatR;

namespace CardService.Application.Commands.SetDefaultCard;

public record SetDefaultCardCommand(
    Guid CardId,
    Guid UserId
) : IRequest<Unit>;