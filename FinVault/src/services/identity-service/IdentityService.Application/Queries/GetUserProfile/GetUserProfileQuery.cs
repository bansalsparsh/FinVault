using MediatR;
using FinVault.Shared.Contracts.Identity.Responses;

namespace IdentityService.Application.Queries.GetUserProfile;

public record GetUserProfileQuery(
    Guid UserId
) : IRequest<UserProfileResponse>;