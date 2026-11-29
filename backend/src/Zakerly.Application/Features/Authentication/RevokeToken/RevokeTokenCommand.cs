using MediatR;

namespace Zakerly.Application.Features.Authentication.RevokeToken;

public record RevokeTokenCommand(string? RefreshToken = null, bool RevokeAll = false) : IRequest<RevokeTokenResponse>;