using MediatR;

namespace Zakerly.Application.Features.Authorization.PlatformRoles.AssignPlatformRole;

public record AssignPlatformRoleCommand(Guid UserId, int PlatformRoleId) : IRequest<AssignPlatformRoleResponse>;