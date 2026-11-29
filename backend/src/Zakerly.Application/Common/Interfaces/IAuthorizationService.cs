using System.Security.Claims;

namespace Zakerly.Application.Common.Interfaces;

public interface IAuthorizationService
{
    Task<bool> HasPermissionAsync(Guid userId, string permissionKey, object? resource = null);
    Task<int> GetPermissionVersionAsync(Guid userId);
    Task<bool> HasPlatformRoleAsync(Guid userId, string roleName);
}