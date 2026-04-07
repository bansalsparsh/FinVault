using MediatR;

namespace IdentityService.Application.Queries.GetActiveSessions;

public record GetActiveSessionsQuery(
    Guid UserId
) : IRequest<List<string>>;