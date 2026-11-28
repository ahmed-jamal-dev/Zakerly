namespace Zakerly.Application.Features.Authorization.PlatformRoles.GetUserPlatformRoles;

public record GetUserPlatformRolesResponse(List<PlatformRoleDto> PlatformRoles);

public record PlatformRoleDto(int Id, string Name, string Description);