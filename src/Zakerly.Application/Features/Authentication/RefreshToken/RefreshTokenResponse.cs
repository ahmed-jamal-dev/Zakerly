namespace Zakerly.Application.Features.Authentication.RefreshToken;

public record RefreshTokenResponse(
    string AccessToken,
    string RefreshToken,
    int ExpiresInSeconds);