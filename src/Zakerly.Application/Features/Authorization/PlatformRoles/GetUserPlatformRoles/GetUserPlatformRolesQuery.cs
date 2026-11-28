using MediatR;

namespace Zakerly.Application.Features.Authorization.PlatformRoles.GetUserPlatformRoles;

public record GetUserPlatformRolesQuery(Guid UserId) : IRequest<GetUserPlatformRolesResponse>;