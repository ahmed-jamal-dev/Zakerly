using MediatR;
using Zakerly.Application.Common.Exceptions;
using Zakerly.Domain.Entities.Authorization;
using Zakerly.Domain.Interfaces.Repositories;
using Zakerly.Domain.Interfaces.Security;

namespace Zakerly.Application.Features.Authentication.Login;

public class LoginCommandHandler
    : IRequestHandler<LoginCommand, LoginResponse>
{
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUserRepository _userRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IJwtProvider _jwtProvider;

    public LoginCommandHandler(
        IUserRepository userRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IPasswordHasher passwordHasher,
        IJwtProvider jwtProvider)
    {
        _userRepository = userRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _passwordHasher = passwordHasher;
        _jwtProvider = jwtProvider;
    }

    public async Task<LoginResponse> Handle(
        LoginCommand request,
        CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmailAsync(
            request.Email,
            cancellationToken);
        if (user is null)
            throw new InvalidCredentialsException();
        if (!_passwordHasher.Verify(
                request.Password,
                user.PasswordHash))
        {
            throw new InvalidCredentialsException();
        }

        var accessToken = _jwtProvider.GenerateAccessToken(user);
        var refreshToken = _jwtProvider.GenerateRefreshToken();
        var refreshTokenHash = _jwtProvider.HashRefreshToken(refreshToken);

        var refreshTokenEntity = new Zakerly.Domain.Entities.Authorization.RefreshToken(
            user.Id,
            refreshTokenHash,
            DateTime.UtcNow.AddDays(7),
            user.PermissionVersion);

        await _refreshTokenRepository.AddAsync(refreshTokenEntity, cancellationToken);

        var expiresInSeconds = 15 * 60; // 15 minutes

        return new LoginResponse(
            user.Id,
            user.FullName,
            user.Email,
            accessToken,
            refreshToken,
            expiresInSeconds);
    }
}