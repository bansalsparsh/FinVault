using IdentityService.Domain.Entities;

namespace IdentityService.Domain.Interfaces;

public interface IJwtTokenService
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
}