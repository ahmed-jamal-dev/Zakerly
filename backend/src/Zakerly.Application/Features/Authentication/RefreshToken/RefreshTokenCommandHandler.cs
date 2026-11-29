using MediatR;
using Zakerly.Application.Common.Exceptions;
using Zakerly.Domain.Entities.Authorization;
using Zakerly.Domain.Interfaces.Repositories;
using Zakerly.Domain.Interfaces.Security;

namespace Zakerly.Application.Features.Authentication.RefreshToken;

public class RefreshTokenCommandHandler
    : IRequestHandler<RefreshTokenCommand, RefreshTokenResponse>
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IUserRepository _userRepository;
    private readonly IJwtProvider _jwtProvider;

    public RefreshTokenCommandHandler(
        IRefreshTokenRepository refreshTokenRepository,
        IUserRepository userRepository,
        IJwtProvider jwtProvider)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _userRepository = userRepository;
        _jwtProvider = jwtProvider;
    }

    public async Task<RefreshTokenResponse> Handle(
        RefreshTokenCommand request,
        CancellationToken cancellationToken)
    {
        var refreshTokenHash = _jwtProvider.HashRefreshToken(request.RefreshToken);

        var storedToken = await _refreshTokenRepository.GetByTokenHashAsync(refreshTokenHash, cancellationToken);
        if (storedToken == null)
        {
            throw new InvalidCredentialsException();
        }

        // Check if token is active (not revoked and not expired)
        if (!storedToken.IsActive)
        {
            // If token was rotated (replaced by another), revoke all user tokens (possible token reuse attack)
            if (storedToken.ReplacedByTokenHash != null)
            {
                await _refreshTokenRepository.RevokeAllUserTokensAsync(
                    storedToken.UserId,
                    "potential_token_reuse_attack",
                    cancellationToken);
            }
            throw new InvalidCredentialsException();
        }

        // Get user to check permission version and generate new tokens
        var user = await _userRepository.GetByIdAsync(storedToken.UserId, cancellationToken);
        if (user == null || !user.IsActive)
        {
            await _refreshTokenRepository.RevokeAllUserTokensAsync(storedToken.UserId, "user_deactivated", cancellationToken);
            throw new InvalidCredentialsException();
        }

        // Check permission version - if changed, revoke all tokens and require re-login
        if (storedToken.PermissionVersion != user.PermissionVersion)
        {
            await _refreshTokenRepository.RevokeAllUserTokensAsync(user.Id, "permission_version_changed", cancellationToken);
            throw new InvalidCredentialsException();
        }

        // Rotate: mark current token as replaced and create new one
        var newRefreshToken = _jwtProvider.GenerateRefreshToken();
        var newRefreshTokenHash = _jwtProvider.HashRefreshToken(newRefreshToken);

        storedToken.MarkReplacedBy(newRefreshTokenHash);
        await _refreshTokenRepository.UpdateAsync(storedToken, cancellationToken);

        var newRefreshTokenEntity = new Zakerly.Domain.Entities.Authorization.RefreshToken(
            user.Id,
            newRefreshTokenHash,
            DateTime.UtcNow.AddDays(7),
            user.PermissionVersion);

        await _refreshTokenRepository.AddAsync(newRefreshTokenEntity, cancellationToken);

        var accessToken = _jwtProvider.GenerateAccessToken(user);
        var expiresInSeconds = 15 * 60; // 15 minutes

        return new RefreshTokenResponse(accessToken, newRefreshToken, expiresInSeconds);
    }
}