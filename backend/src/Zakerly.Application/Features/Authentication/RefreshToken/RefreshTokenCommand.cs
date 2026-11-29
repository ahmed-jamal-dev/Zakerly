using MediatR;
using Zakerly.Application.Common.DTOs;

namespace Zakerly.Application.Features.Authentication.RefreshToken;

public record RefreshTokenCommand(string RefreshToken) : IRequest<RefreshTokenResponse>;