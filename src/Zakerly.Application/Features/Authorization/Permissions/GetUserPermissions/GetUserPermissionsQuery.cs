using MediatR;

namespace Zakerly.Application.Features.Authorization.Permissions.GetUserPermissions;

public record GetUserPermissionsQuery(Guid UserId) : IRequest<GetUserPermissionsResponse>;