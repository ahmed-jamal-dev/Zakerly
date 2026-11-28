using Zakerly.Domain.Entities;

namespace Zakerly.Domain.Interfaces.Security;

public interface IJwtProvider
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
    string HashRefreshToken(string refreshToken);
    bool ValidateRefreshToken(string refreshToken, string tokenHash);
    // Note: GetPrincipalFromExpiredToken is infrastructure-specific and not part of the domain contract
}