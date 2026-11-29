using MediatR;

namespace Zakerly.Application.Features.Authorization.Permissions.RemoveUserPermission;

public record RemoveUserPermissionCommand(
    Guid UserId,
    Guid PermissionId,
    Guid? CourseId = null) : IRequest<RemoveUserPermissionResponse>;