namespace Zakerly.Application.Features.Authorization.Users.GetUserById;

public record GetUserByIdResponse(UserDto? User);

public record UserDto(
    Guid Id,
    string Email,
    string FullName,
    bool IsActive,
    DateTime CreatedAt,
    List<string> PlatformRoles,
    List<UserPermissionDto> Permissions);

public record UserPermissionDto(Guid PermissionId, string PermissionKey, string PermissionDescription, Guid? CourseId, DateTime? ExpiresAt);