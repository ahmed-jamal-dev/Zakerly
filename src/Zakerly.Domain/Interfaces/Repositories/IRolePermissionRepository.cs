using Zakerly.Domain.Entities.Authorization;

namespace Zakerly.Domain.Interfaces.Repositories;

public interface IRolePermissionRepository
{
    Task<List<RolePermission>> GetByPlatformRoleIdAsync(int platformRoleId, CancellationToken cancellationToken);
    Task<RolePermission?> GetByPlatformRoleIdAndPermissionIdAsync(int platformRoleId, Guid permissionId, CancellationToken cancellationToken);
    Task AddAsync(RolePermission rolePermission, CancellationToken cancellationToken);
    Task DeleteAsync(RolePermission rolePermission, CancellationToken cancellationToken);
}