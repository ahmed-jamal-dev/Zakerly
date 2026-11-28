using Zakerly.Domain.Entities.Authorization;

namespace Zakerly.Domain.Interfaces.Repositories;

public interface IUserPlatformRoleRepository
{
    Task<List<UserPlatformRole>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken);
    Task<UserPlatformRole?> GetByUserIdAndRoleIdAsync(Guid userId, int platformRoleId, CancellationToken cancellationToken);
    Task<List<Guid>> GetUserIdsByRoleIdAsync(int platformRoleId, CancellationToken cancellationToken);
    Task AddAsync(UserPlatformRole userPlatformRole, CancellationToken cancellationToken);
    Task DeleteAsync(UserPlatformRole userPlatformRole, CancellationToken cancellationToken);
}