using MediatR;

namespace Zakerly.Application.Features.Authorization.Permissions.AssignUserPermission;

public record AssignUserPermissionCommand(
    Guid UserId,
    Guid PermissionId,
    Guid? CourseId = null,
    DateTime? ExpiresAt = null) : IRequest<AssignUserPermissionResponse>;