using MediatR;

namespace CardService.Application.Commands.VerifyCard;

public record VerifyCardCommand(
    Guid CardId,
    Guid UserId
) : IRequest<Unit>;