using MediatR;
using FinVault.Shared.Contracts.Identity.Responses;

namespace IdentityService.Application.Queries.GetUserById;

public record GetUserByIdQuery(
    Guid UserId
) : IRequest<UserProfileResponse>;