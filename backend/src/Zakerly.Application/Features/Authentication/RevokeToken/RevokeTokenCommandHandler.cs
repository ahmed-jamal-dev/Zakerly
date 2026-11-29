using MediatR;
using Zakerly.Application.Common.Interfaces;
using Zakerly.Domain.Interfaces.Repositories;
using Zakerly.Domain.Interfaces.Security;

namespace Zakerly.Application.Features.Authentication.RevokeToken;

public class RevokeTokenCommandHandler
    : IRequestHandler<RevokeTokenCommand, RevokeTokenResponse>
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IJwtProvider _jwtProvider;
    private readonly ICurrentUserService _currentUserService;

    public RevokeTokenCommandHandler(
        IRefreshTokenRepository refreshTokenRepository,
        IJwtProvider jwtProvider,
        ICurrentUserService currentUserService)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _jwtProvider = jwtProvider;
        _currentUserService = currentUserService;
    }

    public async Task<RevokeTokenResponse> Handle(
        RevokeTokenCommand request,
        CancellationToken cancellationToken)
    {
        if (!_currentUserService.IsAuthenticated)
        {
            return new RevokeTokenResponse(false, "User not authenticated.");
        }

        var userId = _currentUserService.UserId;

        if (request.RevokeAll)
        {
            await _refreshTokenRepository.RevokeAllUserTokensAsync(userId, "user_requested_revoke_all", cancellationToken);
            return new RevokeTokenResponse(true, "All refresh tokens revoked successfully.");
        }

        if (!string.IsNullOrEmpty(request.RefreshToken))
        {
            var refreshTokenHash = _jwtProvider.HashRefreshToken(request.RefreshToken);
            var storedToken = await _refreshTokenRepository.GetByTokenHashAsync(refreshTokenHash, cancellationToken);

            if (storedToken != null && storedToken.UserId == userId && storedToken.IsActive)
            {
                storedToken.Revoke("user_requested_revoke");
                await _refreshTokenRepository.UpdateAsync(storedToken, cancellationToken);
                return new RevokeTokenResponse(true, "Refresh token revoked successfully.");
            }

            return new RevokeTokenResponse(false, "Refresh token not found or already revoked.");
        }

        return new RevokeTokenResponse(false, "Either RefreshToken or RevokeAll must be provided.");
    }
}