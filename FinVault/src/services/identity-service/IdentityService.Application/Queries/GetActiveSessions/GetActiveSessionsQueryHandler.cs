using IdentityService.Domain.Interfaces;
using MediatR;

namespace IdentityService.Application.Queries.GetActiveSessions;

public class GetActiveSessionsQueryHandler(
    IRefreshTokenRepository refreshTokenRepository
) : IRequestHandler<GetActiveSessionsQuery, List<string>>
{
    public async Task<List<string>> Handle(GetActiveSessionsQuery query, CancellationToken ct)
    {
        var tokens = await refreshTokenRepository.GetActiveSessionsAsync(query.UserId, ct);
        return tokens.Select(t => t.Token).ToList();
    }
}