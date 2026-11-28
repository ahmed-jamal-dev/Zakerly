using Zakerly.Domain.Entities.Authorization;

namespace Zakerly.Domain.Interfaces.Repositories;

public interface IUserPermissionRepository
{
    Task<List<UserPermission>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken);
    Task<UserPermission?> GetByUserIdAndPermissionIdAsync(Guid userId, Guid permissionId, Guid? courseId, CancellationToken cancellationToken);
    Task AddAsync(UserPermission userPermission, CancellationToken cancellationToken);
    Task DeleteAsync(UserPermission userPermission, CancellationToken cancellationToken);
    Task DeleteExpiredAsync(CancellationToken cancellationToken);
}