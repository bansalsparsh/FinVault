using FinVault.Shared.Contracts.Identity.Responses;
using IdentityService.Domain.Interfaces;
using MediatR;

namespace IdentityService.Application.Queries.GetUserProfile;

public class GetUserProfileQueryHandler(
    IUserRepository userRepository
) : IRequestHandler<GetUserProfileQuery, UserProfileResponse>
{
    public async Task<UserProfileResponse> Handle(GetUserProfileQuery query, CancellationToken ct)
    {
        var user = await userRepository.GetByIdAsync(query.UserId, ct);
        if (user is null)
            throw new KeyNotFoundException("User not found.");

        return new UserProfileResponse
        {
            Id = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Role = user.Role,
            IsEmailVerified = user.IsEmailVerified,
            CreatedAt = user.CreatedAt
        };
    }
}