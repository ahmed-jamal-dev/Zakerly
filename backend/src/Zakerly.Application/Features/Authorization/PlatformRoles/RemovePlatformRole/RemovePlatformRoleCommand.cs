using MediatR;

namespace Zakerly.Application.Features.Authorization.PlatformRoles.RemovePlatformRole;

public record RemovePlatformRoleCommand(Guid UserId, int PlatformRoleId) : IRequest<RemovePlatformRoleResponse>;