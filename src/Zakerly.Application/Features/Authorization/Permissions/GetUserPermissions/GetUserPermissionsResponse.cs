namespace Zakerly.Application.Features.Authorization.Permissions.GetUserPermissions;

public record GetUserPermissionsResponse(List<UserPermissionDto> Permissions);

public record UserPermissionDto(Guid PermissionId, string PermissionKey, string PermissionDescription, Guid? CourseId, DateTime? ExpiresAt);